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

        public RelayCommand UpCommand { get; }
        public RelayCommand DownCommand { get; }

        public ElevatorViewModel()
        {
            _currentFloor = 0;
            _message = string.Empty;
            UpCommand = new RelayCommand(MoveUp);
            DownCommand = new RelayCommand(MoveDown);
        }

        public void MoveUp()
        {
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
            if (CurrentFloor > 0)
            {
                CurrentFloor--;
            }
            else
            {
                Message = "This is the ground floor";
            }
        }
    }
}
