using System;
// 장비 통신 인터페이스
using System.Collections.Generic;
using System.Text;
using SmartGridMonitor.Models;

namespace SmartGridMonitor.Services
{
	public interface IDeviceService
	{
		// 초기 장비 목록 로드
		List<EquipmentStatus> InitializeEquipments();

		// 데이터 수신 이벤트
		event Action<List<EquipmentStatus>>? DataReceived;

		// 모니터링 시작 및 중지
		void Start();
		void Stop();
	}
}