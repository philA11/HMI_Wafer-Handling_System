using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMI_Wafer_Handling_System
{
    /// <summary>
    /// Represents a Load Port with a specified number of slots.
    /// </summary>
    public class LoadPort : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;    // Event for property change notifications

        public string Name { get; }    // Name of the Load Port (e.g., "LP1", "LP2")

        // Array to hold slot occupancy status; true = occupied, false = empty
        private bool[] slots;
        public bool[] Slots // 
        {
            get => slots;
            set
            {
                slots = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Slots)));
            }
        }

        // Property to get the count of occupied slots
        public int NumberOfOccupiedSlots
        {
            get { return Slots.Count(s => s); }
        }

        public LoadPort(string name, int slotCount, bool LP_full)   // Constructor
        {
            Name = name;

            if (LP_full == true)        // Initialize all slots to full (true)
            {
                Slots = new bool[slotCount];
                for (int i = 0; i < slotCount; i++)
                {
                    Slots[i] = true;
                }
            }
            else                        // Initialize all slots to empty (false)
                Slots = new bool[slotCount];
        }

        // Method to get the index of the first occupied slot
        public int GetFirstOccupiedSlot()
        {
            for (int i = 0; i < Slots.Length; i++)
            {
                if (Slots[i])           // If the slot is occupied
                {
                    return i;           // Return the index of the first occupied slot
                }
            }
            return -1;                  // Return -1 if no slots are occupied
        }

        // Method to get the index of the first empty slot
        public int GetFirstEmptySlot()
        {
            for (int i = 0; i < Slots.Length; i++)
            {
                if (!Slots[i])          // If the slot is empty
                {
                    return i;           // Return the index of the first empty slot
                }
            }
            return -1;                  // Return -1 if no slots are empty
        }
    }
}
