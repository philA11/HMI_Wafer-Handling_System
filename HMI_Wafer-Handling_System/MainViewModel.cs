using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.Remoting.Channels;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Collections.ObjectModel;

namespace HMI_Wafer_Handling_System
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;    // Event for property change notifications
        public ObservableCollection<string> TransferLog { get; } = new ObservableCollection<string>();  // Log of wafer transfers
        private bool isRunning;                                     // Indicates if the system is running
        public bool CanEditSpeeds => !isRunning;                    // Allow editing speeds only when not running

        // Angle for robot arm animation
        private double robotAngle;
        public double RobotAngle
        {
            get => robotAngle;
            set
            {
                robotAngle = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(RobotAngle)));
            }
        }

        // Speed of robot movement in milliseconds
        private string robotMovementSpeedText = "1000";
        public string RobotMovementSpeedText
        {
            get => robotMovementSpeedText;
            set
            {
                robotMovementSpeedText = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(RobotMovementSpeedText)));
            }
        }

        // Delay for wafer handling in milliseconds
        private string waferHandlingDelayText = "1000";
        public string WaferHandlingDelayText
        {
            get => waferHandlingDelayText;
            set
            {
                waferHandlingDelayText = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(WaferHandlingDelayText)));
            }
        }

        // Properties for Load Ports and Robot
        public LoadPort LoadPort1 { get; }
        public LoadPort LoadPort2 { get; }
        public Robot Robot { get; }

        // Commands for controlling the system
        public ICommand StartCommand { get; }
        public ICommand PauseCommand { get; }

        public MainViewModel()
        {
            // Initialize Load Ports with 25 slots each, LP1 starts full, LP2 starts empty
            LoadPort1 = new LoadPort("LP1", 25, true);
            LoadPort2 = new LoadPort("LP2", 25, false);
            // Initialize Robot at LP1
            Robot = new Robot(Robot.RobotPosition.LP1);
            RobotAngle = 0;

            StartCommand = new RelayCommand(_ => Start(), _ => !isRunning);
            PauseCommand = new RelayCommand(_ => Pause(), _ => isRunning);
        }

        // Main logic for starting the wafer transfer process
        private async void Start()
        {
            int.TryParse(RobotMovementSpeedText, out int RobotMovementSpeed);
            int.TryParse(WaferHandlingDelayText, out int waferHandlingDelay);
            if (RobotMovementSpeed < 100 || RobotMovementSpeed > 10000)     // Validate robot movement speed
            {
                System.Windows.MessageBox.Show("Robot movement speed must be between 100 and 10000 ms.");
                return;
            }
            if (waferHandlingDelay < 100 || waferHandlingDelay > 10000)     // Validate wafer handling delay
            {
                System.Windows.MessageBox.Show("Wafer handling delay must be between 100 and 10000 ms.");
                return;
            }


            isRunning = true;   // Set running state to true
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CanEditSpeeds))); // Notify UI of CanEditSpeeds change

            TransferLog.Add($"Transfer started at {DateTime.Now}"); // Log the start time

            // Main transfer loop
            while (isRunning)
            {
                if (LoadPort1.NumberOfOccupiedSlots == 0)
                {
                    break;  // Exit if LP1 is empty
                }

                if (Robot.hasWafer == true)     // If Robot already has a wafer (in case of restart) move directly to placing it
                {
                    // Move Robot to LP2 to place the wafer
                    Robot.MoveTo(Robot.RobotPosition.LP2);
                    await AnimateRobotRotation(RobotAngle, 90, RobotMovementSpeed);     // Animate rotation to +90 degrees
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Robot)));         // Notify UI of Robot state change
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(RobotAngle)));    // Notify UI of RobotAngle change
                    if (!isRunning) break;                              // stop immediately if Pause was pressed

                    // Find the first empty slot in LP2
                    int destSlotRestart = LoadPort2.GetFirstEmptySlot();

                    Robot.PlaceWafer(LoadPort2);                    // Robot places the wafer onto LP2
                    LoadPort2.Slots[destSlotRestart] = true;        // Mark the slot in LP2 as occupied
                    LoadPort2.Slots = LoadPort2.Slots.ToArray();    // Trigger PropertyChanged for Slots array
                    await Task.Delay(waferHandlingDelay);           // Simulate time delay for placing wafer
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Robot)));     // Notify UI of Robot state change
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(LoadPort2))); // Notify UI of LoadPort1 state change
                    if (!isRunning) break;  // stop immediately if Pause was pressed

                    break;
                }

                // Find the first wafer in LP1
                int sourceSlot = LoadPort1.GetFirstOccupiedSlot();

                // Move Robot to LP1 if not already there
                Robot.MoveTo(Robot.RobotPosition.LP1);
                await AnimateRobotRotation(RobotAngle, -90, RobotMovementSpeed);   // Animate rotation to -90 degrees
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Robot)));     // Notify UI of Robot state change
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(RobotAngle)));
                if (!isRunning) break;  // stop immediately if Pause was pressed

                // Pick up wafer from LP1
                Robot.PickUpWafer(LoadPort1);                     // Robot picks up a wafer from LP1
                LoadPort1.Slots[sourceSlot] = false;              // Mark the slot in LP1 as empty
                LoadPort1.Slots = LoadPort1.Slots.ToArray();      // Trigger PropertyChanged for Slots array
                await Task.Delay(waferHandlingDelay);             // Simulate time delay for picking up wafer
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Robot)));     // Notify UI of Robot state change
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(LoadPort1))); // Notify UI of LoadPort1 state change
                TransferLog.Add($"Picked wafer from {LoadPort1.Name} slot {sourceSlot + 1} at {DateTime.Now}");
                if (!isRunning) break;  // stop immediately if Pause was pressed

                // Move Robot to LP2 to place the wafer
                Robot.MoveTo(Robot.RobotPosition.LP2);
                await AnimateRobotRotation(RobotAngle, 90, RobotMovementSpeed);   // Animate rotation to +90 degrees
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Robot)));         // Notify UI of Robot state change
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(RobotAngle)));    // Notify UI of RobotAngle change
                if (!isRunning) break;  // stop immediately if Pause was pressed

                // Find the first empty slot in LP2
                int destSlot = LoadPort2.GetFirstEmptySlot();

                Robot.PlaceWafer(LoadPort2);                    // Robot places the wafer onto LP2
                LoadPort2.Slots[destSlot] = true;               // Mark the slot in LP2 as occupied
                LoadPort2.Slots = LoadPort2.Slots.ToArray();    // Trigger PropertyChanged for Slots array
                await Task.Delay(waferHandlingDelay);           // Simulate time delay for placing wafer
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Robot)));     // Notify UI of Robot state change
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(LoadPort2))); // Notify UI of LoadPort1 state change
                TransferLog.Add($"Placed wafer to {LoadPort2.Name} slot {destSlot + 1} at {DateTime.Now}"); // Log the placement
                if (!isRunning) break;  // stop immediately if Pause was pressed
            }
            
            TransferLog.Add($"Transfer process completed at {DateTime.Now}");   // Log the completion time
            isRunning = false;  // Set running state to false
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CanEditSpeeds))); // Notify UI of CanEditSpeeds change
        }

        // Logic for pausing the wafer transfer process
        private void Pause()
        {
            isRunning = false;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Robot)));         // Notify UI of Robot state change
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CanEditSpeeds))); // Notify UI of CanEditSpeeds change
        }

        // Animate the robot rotation from fromAngle to toAngle over the specified duration
        private async Task AnimateRobotRotation(double fromAngle, double toAngle, int duration = 1000)
        {
            int steps = 20; // Number of animation steps
            double angleStep = (toAngle - fromAngle) / steps;
            int delay = duration / steps;
            for (int i = 0; i <= steps; i++)
            {
                RobotAngle = fromAngle + i * angleStep;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(RobotAngle)));    // Notify UI of RobotAngle change
                await Task.Delay(delay);
            }
        }
    }
}
