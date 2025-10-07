using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMI_Wafer_Handling_System
{
    /// <summary>
    /// Represents a Robot that can move between Load Ports and handle wafers.
    /// </summary>
    public class Robot
    {
        public bool hasWafer { get; private set; }              // Indicates if the robot is currently holding a wafer
        public enum RobotPosition { LP1, LP2, neutral }         // Possible positions of the robot
        public RobotPosition Position { get; private set; }     // Current position of the robot (e.g., "LP1", "LP2")

        public Robot(RobotPosition startPosition = RobotPosition.neutral)   // Constructor
        {
            hasWafer = false;           // Initially, the robot is not holding a wafer
            Position = startPosition;   // Initial position
        }

        // Method to move the robot to a new position
        public void MoveTo(RobotPosition newPosition)
        {
            Position = newPosition;
        }

        // Method to pick up a wafer from the specified Load Port
        public bool PickUpWafer(LoadPort loadPort)
        { 
            if (!hasWafer && loadPort.NumberOfOccupiedSlots > 0)
            {
                hasWafer = true;
                return true;    // Successfully picked up a wafer
            }
            return false;       // Failed to pick up a wafer
        }

        // Method to place a wafer onto the specified Load Port
        public bool PlaceWafer(LoadPort loadPort)
        { 
            if (hasWafer && loadPort.NumberOfOccupiedSlots < loadPort.Slots.Length)
            {
                hasWafer = false;
                return true;    // Successfully placed the wafer
            }
            return false;       // Failed to place the wafer
        }
    }
}
