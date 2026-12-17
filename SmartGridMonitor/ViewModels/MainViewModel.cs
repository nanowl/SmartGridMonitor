using System;
using System.Collections.Generic;
using System.Text;

using System.Collections.ObjectModel;		// UI와 자동 연동되는 리스트(ObservableCollection)용
using System.Windows;                   // Application.Current.Dispatcher 사용을 위한 네임스페이스
using CommunityToolkit.Mvvm.ComponentModel;	
using CommunityToolkit.Mvvm.Input;
using SmartGridMonitor.Models;
using SmartGridMonitor.Services;

namespace SmartGridMonitor.ViewModels
{
	public partial class MainViewModel : ObservableObject
	{
		private readonly IDeviceService _deviceService;

		// 화면에 바인딩되는 장비 목록 및 알람 로그 목록
		public ObservableCollection<EquipmentStatus> Equipments { get; } = new();
		public ObservableCollection<AlarmLog> AlarmLogs { get; } = new();

		// Setup/Tuning 패널에서 선택된 장비
		[ObservableProperty]
		private EquipmentStatus? _selectedEquipment;

		[ObservableProperty]
		private bool _isMonitoring;

		[ObservableProperty]
		private string _connectionStatusText = "대기 중 (Disconnected)";

		public MainViewModel()
		{
			// 추후 DI(의존성 주입)로 확장 가능하도록 인터페이스 참조
			_deviceService = new VirtualDeviceService();
			_deviceService.DataReceived += OnDeviceDataReceived;

			foreach (var eq in _deviceService.InitializeEquipments())
			{
				Equipments.Add(eq);
			}

			if (Equipments.Count > 0)
			{
				SelectedEquipment = Equipments[0];
			}
		}

		[RelayCommand]
		private void StartMonitoring()
		{
			_deviceService.Start();
			IsMonitoring = true;
			ConnectionStatusText = "장비 통신 연결됨 (Monitoring...)";
		}

		[RelayCommand]
		private void StopMonitoring()
		{
			_deviceService.Stop();
			IsMonitoring = false;
			ConnectionStatusText = "통신 중지됨 (Stopped)";
		}

		[RelayCommand]
		private void ClearLogs()
		{
			AlarmLogs.Clear();
		}

		private void OnDeviceDataReceived(List<EquipmentStatus> updatedList)
		{
			// 백그라운드 스레드 -> UI 스레드 마샬링
			Application.Current.Dispatcher.InvokeAsync(() =>
			{
				foreach (var eq in updatedList)
				{
					bool tempOver = eq.Temperature > eq.MaxTempThreshold;
					bool currentOver = eq.CurrentAmpere > eq.MaxCurrentThreshold;

					eq.IsWarning = tempOver || currentOver;

					if (tempOver)
					{
						AddAlarmLog(eq.EquipmentName, "온도(°C)", eq.Temperature, eq.MaxTempThreshold);
					}
					if (currentOver)
					{
						AddAlarmLog(eq.EquipmentName, "전류(A)", eq.CurrentAmpere, eq.MaxCurrentThreshold);
					}
				}
			});
		}

		private void AddAlarmLog(string eqName, string param, double measured, double threshold)
		{
			AlarmLogs.Insert(0, new AlarmLog
			{
				Timestamp = DateTime.Now,
				EquipmentName = eqName,
				Parameter = param,
				MeasuredValue = measured,
				ThresholdValue = threshold,
				Message = $"{param} 임계치 초과 ({measured} / 기준 {threshold})"
			});

			// 메모리 관리를 위해 최근 100건만 유지
			if (AlarmLogs.Count > 100)
			{
				AlarmLogs.RemoveAt(AlarmLogs.Count - 1);
			}
		}
	}
}