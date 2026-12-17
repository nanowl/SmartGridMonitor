// 1초 주기 가상 센서 데이터 시뮬레이터
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using SmartGridMonitor.Models;

namespace SmartGridMonitor.Services
{
	public class VirtualDeviceService : IDeviceService
	{
		private readonly List<EquipmentStatus> _equipments; // 가상 장비 목록을 보관하는 내부리스트
		private readonly Random _random = new(); // 매초 변동하는 센서 수치를 흉내내는 난수 생성기
		private CancellationTokenSource? _cts; //백그라운드에서 돌아가는 무한루프를 안전하게 멈추기 위한 취소 신호기

		public event Action<List<EquipmentStatus>>? DataReceived; // 데이터가 갱신될 때마다 ViewModel에 알려줌

		public VirtualDeviceService()
		{
			_equipments = new List<EquipmentStatus>
						{
								new() { EquipmentId = "EQ-01", EquipmentName = "주 구동 모터", MaxTempThreshold = 75.0, MaxCurrentThreshold = 30.0 },
								new() { EquipmentId = "EQ-02", EquipmentName = "냉각 칠러", MaxTempThreshold = 45.0, MaxCurrentThreshold = 15.0 },
								new() { EquipmentId = "EQ-03", EquipmentName = "컨베이어 벨트", MaxTempThreshold = 60.0, MaxCurrentThreshold = 20.0 }
						};
		}

		public List<EquipmentStatus> InitializeEquipments() => _equipments;

		public void Start()
		{
			if (_cts != null) return; // 이미 실행중이라면 중복실행을 방지

			// 새로운 취소 토큰 발급기 생성
			_cts = new CancellationTokenSource();
			var token = _cts.Token;

			// 백그라운드 스레드에서 1초마다 센서 데이터 시뮬레이션
			// UI 화면이 멈추지 않도록 별도의 백그라운드 스레드에서 반복 작업 실행
			Task.Run(async () => 
			{
				// 취소(Stop) 요청이 들어오기 전까지 계속 반복
				while (!token.IsCancellationRequested) 
				{
					// 등록된 모든 장비를 하나씩 순회하며 가상 센서 값 갱신
					foreach (var eq in _equipments)
					{
						// 임계치 근처까지 오르내리는 가상 데이터 생성
						// 기존 eq.Temperature = ... 줄을 지우고 아래 내용으로 교체
						double baseTemp = eq.EquipmentId switch
						{
							"EQ-01" => 65.0, // 주 구동 모터 기본 온도
							"EQ-02" => 35.0, // 냉각 칠러 기본 온도
							_ => 48.0  // 컨베이어 벨트 기본 온도
						};

						eq.Temperature = Math.Round(baseTemp + (_random.NextDouble() * 20.0 - 5.0), 1);
						eq.CurrentAmpere = Math.Round(eq.MaxCurrentThreshold * (0.60 + _random.NextDouble() * 0.45), 1);
					}

					// 데이터 갱신이 끝났음을 구독자(MainViewModel)에게 알림
					// ?.Invoke는 구독자가 최소 한 명 이상 있을 때만 이벤트를 실행함
					DataReceived?.Invoke(_equipments);

					// 1000ms(1초) 동안 비동기로 대기
					// 대기 중에 Stop()이 호출되면 token을 감지해 즉시 작업을 중단함
					await Task.Delay(1000, token);
				}
			}, token);
		}

		public void Stop()
		{
			_cts?.Cancel();
			_cts?.Dispose();
			_cts = null;
		}
	}
}