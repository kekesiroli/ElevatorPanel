using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElevatorPanel.ViewModels
{
    public class ElevatorViewModel : ViewModelBase
    {
        private int _currentFloor;
        private string _message;
        private DoorState _door;
        private int _passengerCount;

        public int CurrentFloor
        {
            get { return _currentFloor; }
            set
            {
                _currentFloor = value;
                OnPropertyChanged(nameof(CurrentFloor));
                OnPropertyChanged(nameof(FloorName));
            }
        }

        public DoorState Door
        {
            get { return _door; }
            set { _door = value; OnPropertyChanged(nameof(Door)); }
        }
        public string Message
        {
            get { return _message; }
            set
            {
                _message = value; OnPropertyChanged(nameof(Message));
            }
        }
        public string FloorName
        {
            get
            {
                if (CurrentFloor == 0)
                {
                    return "Ground Floor";
                }
                else if (CurrentFloor == 5)
                {
                    return "Top Floor";
                }
                else
                {
                    return $"Floor {CurrentFloor}";
                }
            }
        }

        public int PassengerCount
        {
            get { return _passengerCount; }
            set { _passengerCount = value; OnPropertyChanged(nameof(PassengerCount)); OnPropertyChanged(nameof(TotalWeight)); OnPropertyChanged(nameof(IsOverLoaded)); }
        }

        public int TotalWeight
        {
            get { return _passengerCount * 75; }
        }
        public bool IsOverLoaded
        {
            get { return TotalWeight > 400; }
        }

        public RelayCommand UpCommand { get; }
        public RelayCommand DownCommand { get; }
        public RelayCommand OpenDoorCommand { get; }
        public RelayCommand CloseDoorCommand { get; }

        public ElevatorViewModel()
        {
            _currentFloor = 0;
            _message = string.Empty;
            _door = DoorState.Closed;
            _passengerCount = 0;
            UpCommand = new RelayCommand(MoveUp);
            DownCommand = new RelayCommand(MoveDown);
            OpenDoorCommand = new RelayCommand(OpenDoor);
            CloseDoorCommand = new RelayCommand(CloseDoor);
        }

        public void MoveUp()
        {
            if (!IsReadyToMove()) return;

            if (CurrentFloor < 5)
            {
                CurrentFloor++;
            }
            else
            {
                Message = "This is the top floor";
            }
        }

        public void MoveDown()
        {
            if (!IsReadyToMove()) return;

            if (CurrentFloor > 0)
            {
                CurrentFloor--;
            }
            else
            {
                Message = "This is the ground floor";
            }
        }

        public void OpenDoor()
        {
            Door = DoorState.Open;
            Message = string.Empty;
        }

        public void CloseDoor()
        {
            Door = DoorState.Closed;
            Message = string.Empty;
        }

        private bool IsReadyToMove()
        {
            if (Door == DoorState.Open)
            {
                Message = "Close the door first!";
                return false;
            }
            return true;
        }

        public void PassengerIn()
        {
            if (Door == DoorState.Closed)
            {
                Message = "Open the door first!";
            }
            else if (IsOverLoaded)
            {
                Message = "The elevator is overloaded!";
            }
            else
            {
                PassengerCount++;
                Message = string.Empty;
            }
        }

        public void PassengerOut()
        {
            if (Door == DoorState.Closed)
            {
                Message = "Open the door first!";
            }
            else if (PassengerCount <= 0)
            {
                Message = "The elevator is empty!";
            }
            else if (PassengerCount > 1)
            {
                PassengerCount--;
                Message = string.Empty;
            }
        }
    }
}
