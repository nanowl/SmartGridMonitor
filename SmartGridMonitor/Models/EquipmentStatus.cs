// 장비 상태 및 센서 데이터 모델
using CommunityToolkit.Mvvm.ComponentModel;

namespace SmartGridMonitor.Models
{
    public partial class EquipmentStatus : ObservableObject
    {
        public string EquipmentId { get; set; } = string.Empty;
        public string EquipmentName { get; set; } = string.Empty;

        // 실시간 센서 측정값 (UI 자동 갱신을 위해 ObservableProperty 사용)
        [ObservableProperty]
        private double _temperature;

        [ObservableProperty]
        private double _currentAmpere;

        [ObservableProperty]
        private bool _isWarning;

        // 장비 셋업/튜닝용 임계치 (사용자가 화면에서 수정 가능)
        [ObservableProperty]
        private double _maxTempThreshold = 75.0;

        [ObservableProperty]
        private double _maxCurrentThreshold = 30.0;
    }
}