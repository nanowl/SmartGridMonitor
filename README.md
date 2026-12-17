# SmartGrid Monitor

**실시간 설비 모니터링 및 임계치 제어(Setup/Tuning) HMI 시뮬레이터**

C# / WPF / .NET 10과 MVVM 패턴을 기반으로, 스마트 팩토리의 핵심 설비 3종(주 구동 모터, 냉각 칠러, 컨베이어 벨트)의 온도·전류를 실시간으로 감시하고 운영자가 허용 임계치를 즉시 튜닝할 수 있는 데스크톱 HMI 시뮬레이터입니다.

## 🛠 기술 스택 및 개발 환경

* **OS / IDE:** Windows 11, Visual Studio

* **Framework / Language:** .NET 10, C#, WPF (XAML)

* **Architecture:** MVVM (`CommunityToolkit.Mvvm`), Interface-based Service Layer (`IDeviceService`)

* **Concurrency:** `Task.Run`, `CancellationTokenSource`, `Dispatcher.InvokeAsync`

## 🏗 시스템 아키텍처

```
[ View (MainWindow.xaml) ]
   │  ▲  Data Binding / Command (RelayCommand)
   ▼  │
[ ViewModel (MainViewModel.cs) ]
   │  ▲  DataReceived 이벤트 (Dispatcher.InvokeAsync UI 스레드 마샬링)
   ▼  │
[ Service Layer (IDeviceService 인터페이스) ]
   └── VirtualDeviceService.cs  (1초 주기 가상 센서 시뮬레이터)
   ※ 추후 TcpDeviceService 등 실제 통신 구현체로 교체 가능하도록 분리
   │
   ▼
[ Model (EquipmentStatus.cs, AlarmLog.cs) ]

```

* **확장 가능한 통신 계층 분리:** `MainViewModel`이 구체 클래스가 아닌 `IDeviceService` 인터페이스에만 의존하도록 설계했습니다. 현재는 실제 설비가 없는 개발 환경을 고려해 `VirtualDeviceService`로 시뮬레이션하고 있으며, 추후 TCP/IP 소켓이나 RS-232/485 시리얼 통신 구현체를 추가하더라도 핵심 UI와 알람 로직 수정 없이 교체할 수 있습니다.

## 🎬 주요 기능 및 시연 결과

> **시연 자료 첨부 위치:** 각 항목 아래에 캡처 이미지 또는 MP4에서 변환한 GIF 파일을 배치해 주세요.

### 1. 초기 대기 화면

* 실행 직후 상단 상태가 `대기 중 (Disconnected)`으로 표시되며, 좌측 설비 현황(`EQ-01 ~ EQ-03`)과 우측 임계치 설정 패널(기본 선택: 주 구동 모터, 최대 허용 온도 `75°C` / 최대 허용 전류 `30A`)이 초기값으로 바인딩됩니다.

* *(스크린샷 첨부: `docs/01_idle.png`)*

### 2. 실시간 모니터링 시작 및 다중 장비 알람 감지

* `[모니터링 시작]` 클릭 시 상태가 `장비 통신 연결됨 (Monitoring...)`으로 전환되고, 1초 주기로 3개 장비의 온도·전류가 갱신됩니다.

* 임계치 초과 시 경고 상태(`IsWarning`) 체크박스가 활성화되며 하단 알람 로그에 최신순으로 기록됩니다.

  * 검증 예시: `컨베이어 벨트` 전류 `20.2A / 기준 20A`, `냉각 칠러` 전류 `15.6A / 기준 15A`, `주 구동 모터` 전류 `31.3A / 기준 30A` 및 온도 `75.8°C / 기준 75°C`

* *(GIF 첨부: `docs/02_monitoring.gif`)*

### 3. 실시간 임계치 튜닝(Setup/Tuning) 및 기준값 즉시 반영

* 좌측 표에서 **`컨베이어 벨트(EQ-03)`** 선택 후 우측 `최대 허용 온도`를 `60`에서 `0`으로 변경 시, 센서 온도는 독립적으로 계속 변동(`46.5°C → 45.1°C → 53.3°C → 56.8°C`)하면서 하단 알람 로그의 `기준값: 0`에 즉시 반영되어 경고가 발생합니다.

* *(GIF 첨부: `docs/03_tuning.gif`)*

### 4. 모니터링 중지 및 알람 로그 초기화

* `[모니터링 중지]` 클릭 시 `CancellationTokenSource`로 백그라운드 루프를 안전하게 종료하고 상태를 `통신 중지됨 (Stopped)`으로 전환합니다.

* `[로그 초기화]` 클릭 시 현재 통신 상태와 마지막 측정값은 유지한 채 하단 알람 로그 테이블만 깔끔하게 비웁니다.

* *(GIF 첨부: `docs/04_stop_clear.gif`)*

## ⚙️ 핵심 기술 구현 포인트

* **비동기 데이터 수신:** `Task.Run`과 `CancellationTokenSource`로 1초 주기 데이터 수신 루프를 백그라운드 스레드로 분리해 UI 프리징을 방지했습니다.

* **UI 스레드 안전성:** `Application.Current.Dispatcher.InvokeAsync`를 통해 백그라운드 데이터를 `ObservableCollection<AlarmLog>`에 안전하게 마샬링했습니다.

* **메모리 관리:** 장시간 구동 시 알람 로그가 무한정 쌓이지 않도록 최근 **100건만 유지**하도록 제한했습니다.

## 🔧 트러블슈팅 경험

1. **임계치 `0` 설정 시 센서 현재 온도까지 `0`으로 고정되는 문제**

   * **원인:** `VirtualDeviceService`에서 가상 온도 생성 시 `MaxTempThreshold`에 난수 비율을 곱해 계산하고 있었음.

   * **해결:** 실제 설비 동작과 동일하게, 임계치와 무관하게 장비별 기본 운전 온도(`EQ-01: 65°C`, `EQ-02: 35°C`, `EQ-03: 48°C`)를 기준으로 독립적인 난수가 생성되도록 수정.

2. **XAML 중복 컴파일 및 리소스 경로 예외**

   * **원인:** 이전 빌드 캐시(`bin`/`obj`) 충돌과 `x:Class` 중복 정의, `App.xaml`의 `StartupUri` 경로 불일치로 `IComponentConnector.Connect` 중복 오류 및 `mainwindow.xaml 리소스 없음` 예외 발생.

   * **해결:** 솔루션 정리 및 `bin`/`obj` 캐시 재생성, `MainWindow.xaml` 빌드 작업(`Page`) 속성과 `StartupUri` 경로 일치로 해결.

## 🚀 향후 확장 계획

* `IDeviceService` 기반 **TCP/IP 소켓 통신(`TcpDeviceService`)** 및 **RS-232/485 시리얼 통신** 모듈 추가

* 에어 컴프레서 등 추가 공정 설비 모델링 확장

* 주의(Warning) / 위험(Trip) **2단계 알람 임계치 분리** 및 **CSV 로그 내보내기** 기능

* 다크 테마 스타일 및 `IsWarning` 상태 행 색상 강조 트리거 적용