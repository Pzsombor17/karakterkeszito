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
        private string _name = "";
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
                OnPropertyChanged(nameof(Health));
                OnPropertyChanged(nameof(CombatPower));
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
                OnPropertyChanged(nameof(AttackPower));
                OnPropertyChanged(nameof(Mana));
                OnPropertyChanged(nameof(CombatPower));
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
                OnPropertyChanged(nameof(Health));
                OnPropertyChanged(nameof(Defense));
                OnPropertyChanged(nameof(Mana));
                OnPropertyChanged(nameof(CombatPower));
            }
        }
        private int _strength;
        public int Strength
        {
            get { return _strength; }
            set
            {
                _strength = value;
                OnPropertyChanged(nameof(Strength));
                OnPropertyChanged(nameof(AttackPower));
                OnPropertyChanged(nameof(CombatPower));
            }
        }
        private bool _hasShield;
                public bool HasShield
        {
            get { return _hasShield; }
            set
            {
                _hasShield = value;
                OnPropertyChanged(nameof(HasShield));
                OnPropertyChanged(nameof(Defense));
                OnPropertyChanged(nameof(CombatPower));
            }
        }
        private bool _hasLegendaryWeapon;
        public bool HasLegendaryWeapon
        {
            get { return _hasLegendaryWeapon; }
            set
            {
                _hasLegendaryWeapon = value;
                OnPropertyChanged(nameof(HasLegendaryWeapon));
                OnPropertyChanged(nameof(AttackPower));
                OnPropertyChanged(nameof(CombatPower));
            }
        } 
        private bool _hasAmulett;
        public bool HasAmulett
        {
            get { return _hasAmulett; }
            set
            {
                _hasAmulett = value;
                OnPropertyChanged(nameof(HasAmulett));
                OnPropertyChanged(nameof(Mana));
                OnPropertyChanged(nameof(CombatPower));
            }
        }

        public int Health
        {
            get
            {
                int health = 100;
                health += _level * 10;
                if(_selectedClass == "Ork")
                {
                    health += 50;
                }
                return health;

            }
        }
        public int AttackPower
        {
            get
            {
                
                int attackPower = _strength * 2;
                if (_selectedClass == "Harcos")
                {
                    attackPower += 15;
                }
                if (_hasLegendaryWeapon)
                {
                    attackPower += 25;
                }
                return attackPower;

            }
        }
        public int Defense
        {
            get
            {
                int defense = _level *3;
                if (_hasShield)
                {
                    defense += 30;
                }
                
                return defense;
            }
        }
        public int Mana 
        {
            get
            {
                int mana = _level * 5;
                if (_selectedClass == "Mágus")
                {
                    mana += 50;
                }
                if (_hasAmulett)
                {
                    mana += 50;
                }
                return mana;
                
            }
        }
        public int CombatPower
        {
            get
            {
                return AttackPower + Defense + Mana;
            }
        }
    }
}
