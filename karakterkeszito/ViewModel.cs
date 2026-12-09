using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace karakterkeszito
{
    public class ViewModel : ViewModelBase
    {
        private string _name;
        public string Name
        {
            get { return _name; }
            set
            {
              _name = value;
               OnPropertyChanged(nameof(Name)); 
            }
        }
        private List<string> _races = new()
        {
            "Ember","Elf","Ork","Törpe"
        };
        public List<string> Races
        {
            get { return _races; }
        }
        public string _selectedRace = "Ember";
        public string SelectedRace
        {
            get { return _selectedRace; }
            set
            {
                _selectedRace = value;
                OnPropertyChanged(nameof(SelectedRace));
            }
        }
        private List<string> _characterClasses = new()
        {
            "Harcos","Mágus","Íjász","Tolvaj"
        }; 
        public List<string> CharacterClasses
        {
            get { return _characterClasses; }
        }
        private string _selectedClass = "Harcos";
        public string SelectedClass
        {
            get { return _selectedClass; }
            set
            {
                _selectedClass = value;
                OnPropertyChanged(nameof(SelectedClass));
            }
        }
        private int _level;
        public int Level
        {
            get { return _level; }
            set
            {  
                    _level = value;
                OnPropertyChanged(nameof(Level));
            }
        }
    }
}
