# Vending Machine | C# · WPF 자판기 시뮬레이터

> 현금 투입부터 음료 구매, 재고 차감, 잔액 반환까지의 흐름을 모델링한 Windows 데스크톱 프로젝트입니다.

화면 이벤트와 판매 로직을 분리하고, **사용자의 결제 잔액과 자판기의 보유 현금을 각각 관리**하도록 구성했습니다. 상품 재고에는 직접 구현한 제네릭 단일 연결 리스트를 적용해 자료구조를 도메인 동작과 연결했습니다.

현재 개발 중인 프로젝트입니다. 아래 설명은 소스 코드 기준이며, 빌드를 차단하는 오류와 아직 연결되지 않은 기능은 [현재 상태와 개선 과제](#현재-상태와-개선-과제)에 정리했습니다.

## 기술 스택

| 구분 | 사용 기술 |
| --- | --- |
| 언어 | C# |
| 실행 환경 | .NET 8, Windows |
| UI | WPF, XAML, 코드 비하인드 이벤트 처리 |
| 자료구조 | 직접 구현한 `SinglyLinkedList<T>`, `Dictionary`, `List` |
| 직렬화 | `System.Text.Json` 기반 파일 입출력 유틸리티 |

## 핵심 기능과 구현 범위

| 기능 | 코드에 구현된 내용 | 연결 상태 |
| --- | --- | --- |
| 현금 투입 | 10·50·100·500·1,000원 단위 투입, 잔액 표시 | 사용자 화면에 연결 |
| 결제 한도 | 세션 잔액 최대 7,000원, 지폐 누적액 5,000원 기준 투입 제한 | 세션 로직 구현, 투입 거절 처리 개선 필요 |
| 상품 표시 | 8개 슬롯의 이름·가격·재고 및 미배정·품절 상태 표시 | 사용자 화면에 연결 |
| 음료 구매 | 재고 차감, 결제 잔액 차감, 잔액이 0원이면 세션 종료 | 사용자 화면에 연결 |
| 잔액 반환 | 보유 화폐 수량을 고려한 반환 구성 계산 및 현금 차감 | 사용자 화면에 연결, 반환 불가 예외 처리 개선 필요 |
| 상품 관리 | 상품 등록, 재입고, 이름·가격 변경, 가격별 검색 | 모델·매니저 구현, 관리자 화면 미연결 |
| 관리자 인증 | 비밀번호 비교, 길이·숫자·특수문자 조건 검사 | 인증 로직 구현, 관리자 화면 미연결 |
| JSON 저장·불러오기 | 제네릭 파일 입출력 메서드 및 샘플 데이터 | 실행 흐름에 미연결 |

## 설계 포인트

### 1. 화면과 판매 로직의 책임 분리

`MainWindow`는 버튼 이벤트와 화면 갱신을 처리하고, `VendingService`는 구매·투입·반환 흐름을 조정합니다. 상품과 현금의 실제 상태 변경은 각 매니저에 위임합니다.

```mermaid
flowchart TD
    App[App: 객체 생성 및 의존성 연결] --> UI[MainWindow: 사용자 입력 및 화면 갱신]
    UI --> Service[VendingService: 판매 흐름 조정]
    Service --> Drink[DrinkManager: 상품 및 재고]
    Service --> Session[PaymentSessionManager: 사용자 결제 잔액]
    Service --> Vault[CashVaultManager: 보유 현금 및 반환 계산]
    Drink --> Slots[ItemSlotContainer / ItemSlot]
    Slots --> Stock[SinglyLinkedList: 재고 노드]
    Vault --> Cash[CashSlotContainer / CoinSlot]
```

`VendingService`는 생성자를 통해 상품·현금 매니저를 전달받습니다. 현재 UI는 코드 비하인드 방식이며, MVVM 패턴은 적용하지 않았습니다.

### 2. 결제 세션과 현금 보관함의 상태 분리

- `PaymentSessionManager`: 현재 사용자의 잔액, 지폐 누적액, 투입 한도를 관리합니다.
- `CashVaultManager`: 자판기가 보유한 화폐별 수량과 반환 가능한 구성을 관리합니다.
- `VendingService`: 첫 현금 투입 시 세션을 생성하고, 전액 사용 또는 반환 시 세션을 정리합니다.

이 구조는 사용자가 쓸 수 있는 금액과 기계가 실제로 반환할 수 있는 화폐 구성을 별도로 판단하기 위한 기반입니다. 다만 현재는 투입 승인 전에 보관함에 현금을 반영하므로, 승인 실패 시 두 상태의 일관성을 보장하는 수정이 필요합니다.

### 3. 직접 구현한 연결 리스트를 재고 관리에 적용

`ItemSlot`은 `SinglyLinkedList<int>`의 노드 수를 재고로 사용합니다. 입고 시 `AddLast`, 판매 시 `RemoveFirst`를 호출합니다. 각 노드는 개별 상품의 상세 정보 대신 재고 한 개를 나타내는 값 `0`을 저장합니다.

| 연산 | 현재 구현의 시간 복잡도 |
| --- | --- |
| 재고 수 조회 (`Count`) | O(1) |
| 한 개 판매 (`RemoveFirst`) | O(1) |
| 한 개 입고 (`AddLast`) | O(n), 마지막 노드까지 순회 |

자료구조 학습을 도메인에 적용한 부분입니다. 수량만 필요한 재고에는 정수 카운터가 더 단순하며, 개별 상품 정보가 필요하다면 노드에 식별자·유통기한 등을 저장하는 방향으로 확장할 수 있습니다.

### 4. 화폐 재고를 고려한 거스름돈 계산

`CashVaultManager.Calculate`는 큰 화폐 단위부터 순회하며 필요한 수량과 보유 수량 중 작은 값을 선택합니다. 반환 구성을 먼저 계산하고, 전액 반환이 가능할 때 `Change`에서 보유 수량을 차감합니다.

화폐 종류 수를 d라고 하면 계산은 O(d)이며, 현재 화폐 종류는 5개입니다. 다만 **보유 수량에 제한이 있는 경우 탐욕 방식이 가능한 조합을 놓칠 수 있습니다.** 예를 들어 500원 1개와 100원 6개만 보유한 상태에서 600원을 반환하면, 500원을 먼저 선택한 뒤 실패하지만 100원 6개로는 반환할 수 있습니다. 반환 가능성을 정확히 판단하려면 제한 수량을 고려한 조합 탐색이 필요합니다.

## 프로젝트 구조

```text
Vending_Machine.sln
Vending_Machine/
├── App.xaml.cs                      # 시작 시 객체 생성 및 연결
├── MainWindow.xaml                  # 8개 상품 슬롯과 현금 투입 UI
├── MainWindow.xaml.cs               # 이벤트 처리 및 화면 갱신
└── Source/
    ├── Service/
    │   ├── VendingService.cs        # 투입·구매·반환 흐름
    │   └── AdminService.cs          # 관리자 서비스 골격
    ├── Managers/                    # 상품·현금·결제·인증·파일 처리
    ├── Models/                      # 상품 슬롯, 화폐 슬롯, 비밀번호 등
    ├── Structures/                  # 연결 리스트 및 스택·큐 구현
    ├── Data/                        # inventory.json, cash.json 샘플
    └── UI/                          # 이전 화면 구현 사본
```

구조를 살펴볼 때는 다음 파일을 중심으로 읽을 수 있습니다.

- [VendingService.cs](Vending_Machine/Source/Service/VendingService.cs): 판매 흐름과 구매 가능 여부 판단
- [PaymentSessionManager.cs](Vending_Machine/Source/Managers/PaymentSessionManager.cs): 결제 한도 및 세션 수명 관리
- [CashVaultManager.cs](Vending_Machine/Source/Managers/CashVaultManager.cs): 현금 보관과 반환 구성 계산
- [ItemSlot.cs](Vending_Machine/Source/Models/ItemSlot.cs): 연결 리스트를 활용한 재고 관리
- [ItemSlotContainer.cs](Vending_Machine/Source/Models/ItemSlotContainer.cs): 슬롯 ID·상품명·가격 기준 인덱스 관리

## 빌드 및 실행

### 준비 환경

- Windows
- .NET 8 SDK 또는 .NET 8 대상 빌드를 지원하는 상위 SDK
- IDE 사용 시 WPF 개발을 지원하는 Visual Studio와 `.NET 데스크톱 개발` 워크로드

저장소 루트에서 다음 명령을 사용합니다.

```powershell
dotnet restore Vending_Machine.sln
dotnet build Vending_Machine.sln
dotnet run --project Vending_Machine/Vending_Machine.csproj
```

**현재 소스는 아래 컴파일 오류를 수정해야 실행할 수 있습니다.** 확인에 사용한 명령은 `dotnet build Vending_Machine.sln --no-restore`이며, .NET SDK 10.0.101 환경에서 오류 7개·경고 3개로 실패했습니다.

| 위치 | 확인된 문제 |
| --- | --- |
| `App.xaml.cs` | `VendingService` 생성자는 인수 2개를 받지만 시작 코드에서 인수 3개 전달 |
| `VendingService.CanReturn` | 선언되지 않은 `required` 사용, `out requiredAdditional` 미할당 |
| `MainWindow.xaml.cs` | 버튼 필드 3개에 대한 nullable 초기화 경고 |

시작 데이터는 현재 코드에서 생성됩니다. 8개 슬롯 중 7개에 상품이 등록되며 기본 재고는 각 10개, 화폐 보유 수량은 모두 0개입니다. `Source/Data`의 JSON 파일은 현재 초기 상태에 반영되지 않습니다.

## 현재 상태와 개선 과제

### 실행 및 결제 정확성

- [ ] 생성자 호출과 `CanReturn`의 변수명을 정리해 빌드 오류 해결
- [ ] 구매 가능 여부 검사에서 상품 가격 대신 **구매 후 잔액**의 반환 가능 여부 확인
- [ ] 투입 승인 후 현금 보관함에 반영하여 투입 거절 시 금액 불일치 방지
- [ ] `Purchase` 내부에서도 잔액·슬롯·재고·반환 가능 여부를 검증해 UI 외 호출에 대응
- [ ] 반환 불가능 시 사용자 안내 및 결제 상태 유지 처리
- [ ] 제한된 화폐 수량에서도 가능한 반환 조합을 찾도록 계산 방식 개선

### 기능 확장 및 검증

- [ ] 관리자 화면과 인증·재입고·가격 변경 기능 연결
- [ ] JSON 저장·복원 흐름 연결 및 파일 오류 처리
- [ ] 결제 한도, 품절, 반환 불가, 투입 실패 시 상태 불변 조건에 대한 자동 테스트 추가
- [ ] 중복 화면 소스와 자료구조 폴더명 정리
- [ ] 실행 가능한 버전의 화면 캡처 및 구매·반환 시연 추가

현재 저장소에는 자동 테스트 프로젝트가 없으며, 실행 화면 검증은 수행하지 않았습니다.
