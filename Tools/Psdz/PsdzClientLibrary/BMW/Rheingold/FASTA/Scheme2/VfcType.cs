using System;
using System.CodeDom.Compiler;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Xml.Serialization;

namespace BMW.Rheingold.FASTA.Scheme2
{
    [Serializable]
    [GeneratedCode("Xsd2Code", "3.4.0.26539")]
    [DesignerCategory("code")]
    [XmlRoot(Namespace = "", IsNullable = true)]
    public class VfcType : INotifyPropertyChanged
    {
        private VfcTypeVfcLocation vfcLocationField;

        private VfcTypeVfcObservation vfcObservationField;

        private ObservableCollection<VfcTypeVfcBackground> vfcBackgroundListField;

        private VfcTypeVfcPositionVehicle vfcPositionVehicleField;

        private ObservableCollection<VfcTypeVfcPositionComponent> vfcPositionComponentListField;

        private VfcTypeDiagnosisrelevanceShown diagnosisrelevanceShownField;

        private bool diagnosisrelevanceShownFieldSpecified;

        private VfcTypeDiagnosisrelevanceCase diagnosisrelevanceCaseField;

        private bool diagnosisrelevanceCaseFieldSpecified;

        private VfcTypeDiagnosisrelevanceDataFound diagnosisrelevanceDataFoundField;

        private bool diagnosisrelevanceDataFoundFieldSpecified;

        private VfcTypeDiagnosisrelevanceExceptionsFound diagnosisrelevanceExceptionsFoundField;

        private bool diagnosisrelevanceExceptionsFoundFieldSpecified;

        public VfcTypeVfcLocation VfcLocation
        {
            get
            {
                return vfcLocationField;
            }
            set
            {
                if (vfcLocationField != null)
                {
                    if (!vfcLocationField.Equals(value))
                    {
                        vfcLocationField = value;
                        OnPropertyChanged("VfcLocation");
                    }
                }
                else
                {
                    vfcLocationField = value;
                    OnPropertyChanged("VfcLocation");
                }
            }
        }

        public VfcTypeVfcObservation VfcObservation
        {
            get
            {
                return vfcObservationField;
            }
            set
            {
                if (vfcObservationField != null)
                {
                    if (!vfcObservationField.Equals(value))
                    {
                        vfcObservationField = value;
                        OnPropertyChanged("VfcObservation");
                    }
                }
                else
                {
                    vfcObservationField = value;
                    OnPropertyChanged("VfcObservation");
                }
            }
        }

        [XmlArrayItem("VfcBackground", IsNullable = false)]
        public ObservableCollection<VfcTypeVfcBackground> VfcBackgroundList
        {
            get
            {
                return vfcBackgroundListField;
            }
            set
            {
                if (vfcBackgroundListField != null)
                {
                    if (!vfcBackgroundListField.Equals(value))
                    {
                        vfcBackgroundListField = value;
                        OnPropertyChanged("VfcBackgroundList");
                    }
                }
                else
                {
                    vfcBackgroundListField = value;
                    OnPropertyChanged("VfcBackgroundList");
                }
            }
        }

        public VfcTypeVfcPositionVehicle VfcPositionVehicle
        {
            get
            {
                return vfcPositionVehicleField;
            }
            set
            {
                if (vfcPositionVehicleField != null)
                {
                    if (!vfcPositionVehicleField.Equals(value))
                    {
                        vfcPositionVehicleField = value;
                        OnPropertyChanged("VfcPositionVehicle");
                    }
                }
                else
                {
                    vfcPositionVehicleField = value;
                    OnPropertyChanged("VfcPositionVehicle");
                }
            }
        }

        [XmlArrayItem("VfcPositionComponent", IsNullable = false)]
        public ObservableCollection<VfcTypeVfcPositionComponent> VfcPositionComponentList
        {
            get
            {
                return vfcPositionComponentListField;
            }
            set
            {
                if (vfcPositionComponentListField != null)
                {
                    if (!vfcPositionComponentListField.Equals(value))
                    {
                        vfcPositionComponentListField = value;
                        OnPropertyChanged("VfcPositionComponentList");
                    }
                }
                else
                {
                    vfcPositionComponentListField = value;
                    OnPropertyChanged("VfcPositionComponentList");
                }
            }
        }

        [XmlAttribute]
        public VfcTypeDiagnosisrelevanceShown DiagnosisrelevanceShown
        {
            get
            {
                return diagnosisrelevanceShownField;
            }
            set
            {
                if (!diagnosisrelevanceShownField.Equals(value))
                {
                    diagnosisrelevanceShownField = value;
                    OnPropertyChanged("DiagnosisrelevanceShown");
                }
            }
        }

        [XmlIgnore]
        public bool DiagnosisrelevanceShownSpecified
        {
            get
            {
                return diagnosisrelevanceShownFieldSpecified;
            }
            set
            {
                if (!diagnosisrelevanceShownFieldSpecified.Equals(value))
                {
                    diagnosisrelevanceShownFieldSpecified = value;
                    OnPropertyChanged("DiagnosisrelevanceShownSpecified");
                }
            }
        }

        [XmlAttribute]
        public VfcTypeDiagnosisrelevanceCase DiagnosisrelevanceCase
        {
            get
            {
                return diagnosisrelevanceCaseField;
            }
            set
            {
                if (!diagnosisrelevanceCaseField.Equals(value))
                {
                    diagnosisrelevanceCaseField = value;
                    OnPropertyChanged("DiagnosisrelevanceCase");
                }
            }
        }

        [XmlIgnore]
        public bool DiagnosisrelevanceCaseSpecified
        {
            get
            {
                return diagnosisrelevanceCaseFieldSpecified;
            }
            set
            {
                if (!diagnosisrelevanceCaseFieldSpecified.Equals(value))
                {
                    diagnosisrelevanceCaseFieldSpecified = value;
                    OnPropertyChanged("DiagnosisrelevanceCaseSpecified");
                }
            }
        }

        [XmlAttribute]
        public VfcTypeDiagnosisrelevanceDataFound DiagnosisrelevanceDataFound
        {
            get
            {
                return diagnosisrelevanceDataFoundField;
            }
            set
            {
                if (!diagnosisrelevanceDataFoundField.Equals(value))
                {
                    diagnosisrelevanceDataFoundField = value;
                    OnPropertyChanged("DiagnosisrelevanceDataFound");
                }
            }
        }

        [XmlIgnore]
        public bool DiagnosisrelevanceDataFoundSpecified
        {
            get
            {
                return diagnosisrelevanceDataFoundFieldSpecified;
            }
            set
            {
                if (!diagnosisrelevanceDataFoundFieldSpecified.Equals(value))
                {
                    diagnosisrelevanceDataFoundFieldSpecified = value;
                    OnPropertyChanged("DiagnosisrelevanceDataFoundSpecified");
                }
            }
        }

        [XmlAttribute]
        public VfcTypeDiagnosisrelevanceExceptionsFound DiagnosisrelevanceExceptionsFound
        {
            get
            {
                return diagnosisrelevanceExceptionsFoundField;
            }
            set
            {
                if (!diagnosisrelevanceExceptionsFoundField.Equals(value))
                {
                    diagnosisrelevanceExceptionsFoundField = value;
                    OnPropertyChanged("DiagnosisrelevanceExceptionsFound");
                }
            }
        }

        [XmlIgnore]
        public bool DiagnosisrelevanceExceptionsFoundSpecified
        {
            get
            {
                return diagnosisrelevanceExceptionsFoundFieldSpecified;
            }
            set
            {
                if (!diagnosisrelevanceExceptionsFoundFieldSpecified.Equals(value))
                {
                    diagnosisrelevanceExceptionsFoundFieldSpecified = value;
                    OnPropertyChanged("DiagnosisrelevanceExceptionsFoundSpecified");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public VfcType()
        {
            vfcPositionComponentListField = new ObservableCollection<VfcTypeVfcPositionComponent>();
            vfcPositionVehicleField = new VfcTypeVfcPositionVehicle();
            vfcBackgroundListField = new ObservableCollection<VfcTypeVfcBackground>();
            vfcObservationField = new VfcTypeVfcObservation();
            vfcLocationField = new VfcTypeVfcLocation();
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
