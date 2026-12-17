// 임계치 초과 알람 로그 모델
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartGridMonitor.Models
{
	public class AlarmLog
	{
		public DateTime Timestamp { get; set; }
		public string EquipmentName { get; set; } = string.Empty;
		public string Parameter { get; set; } = string.Empty;
		public double MeasuredValue { get; set; }
		public double ThresholdValue { get; set; }
		public string Message { get; set; } = string.Empty;
	}
}