using BMW.Rheingold.CoreFramework.DatabaseProvider;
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
    public class ActionType : INotifyPropertyChanged
    {
        private object itemField;

        private ObservableCollection<ErrorEntryType> errorListField;

        private ObservableCollection<MsgEntryType> messageListField;

        private ActionTypeResultObject resultObjectField;

        private DateTime startTimeField;

        private DateTime endTimeField;

        private string resultField;

        private string layoutGroupField;

        //[-][XmlElement("EcuAdded", typeof(ActionTypeEcuAdded))]
        //[-][XmlElement("EcuCommunication", typeof(EcuCommunicationType))]
        //[-][XmlElement("EcuValidation", typeof(ActionTypeEcuValidation))]
        //[-][XmlElement("EnterFeedback", typeof(ActionTypeEnterFeedback))]
        //[-][XmlElement("InfoLog", typeof(ActionTypeInfoLog))]
        //[-][XmlElement("InfoTable", typeof(ActionTypeInfoTable))]
        //[-][XmlElement("MeasuringAction", typeof(ActionTypeMeasuringAction))]
        //[-][XmlElement("MethodCall", typeof(MethodCallType))]
        //[-][XmlElement("ObjectCalculation", typeof(ObjectCalculationType))]
        //[-][XmlElement("ServiceCodeEnter", typeof(ServiceCodeType))]
        //[-][XmlElement("SwtAction", typeof(ActionTypeSwtAction))]
        //[-][XmlElement("SwtDeactivationList", typeof(SwtDeactivationListType))]
        //[-][XmlElement("TherapyPlanExecution", typeof(ActionTypeTherapyPlanExecution))]
        //[-][XmlElement("UiDiagnosisCodeDisplay", typeof(DiagnosiscodeType))]
        //[-][XmlElement("UiDialog", typeof(MessageType))]
        //[-][XmlElement("UiDisplayNavicards", typeof(ActionTypeUiDisplayNavicards))]
        //[-][XmlElement("UiDocumentDisplay", typeof(DocumentType))]
        //[-][XmlElement("UiObjectDisplay", typeof(ObjectDisplayType))]
        //[-][XmlElement("VehicleTest", typeof(VehicleTestType))]
        //[-][XmlElement("VoChange", typeof(ActionTypeVoChange))]
        //[-][XmlElement("VoWrite", typeof(ActionTypeVoWrite))]
        public object Item
        {
            get
            {
                return itemField;
            }
            set
            {
                if (itemField != null)
                {
                    if (!itemField.Equals(value))
                    {
                        itemField = value;
                        OnPropertyChanged("Item");
                    }
                }
                else
                {
                    itemField = value;
                    OnPropertyChanged("Item");
                }
            }
        }

        [XmlArrayItem("Error", IsNullable = false)]
        public ObservableCollection<ErrorEntryType> ErrorList
        {
            get
            {
                return errorListField;
            }
            set
            {
                if (errorListField != null)
                {
                    if (!errorListField.Equals(value))
                    {
                        errorListField = value;
                        OnPropertyChanged("ErrorList");
                    }
                }
                else
                {
                    errorListField = value;
                    OnPropertyChanged("ErrorList");
                }
            }
        }

        [XmlArrayItem("Message", IsNullable = false)]
        public ObservableCollection<MsgEntryType> MessageList
        {
            get
            {
                return messageListField;
            }
            set
            {
                if (messageListField != null)
                {
                    if (!messageListField.Equals(value))
                    {
                        messageListField = value;
                        OnPropertyChanged("MessageList");
                    }
                }
                else
                {
                    messageListField = value;
                    OnPropertyChanged("MessageList");
                }
            }
        }

        public ActionTypeResultObject ResultObject
        {
            get
            {
                return resultObjectField;
            }
            set
            {
                if (resultObjectField != null)
                {
                    if (!resultObjectField.Equals(value))
                    {
                        resultObjectField = value;
                        OnPropertyChanged("ResultObject");
                    }
                }
                else
                {
                    resultObjectField = value;
                    OnPropertyChanged("ResultObject");
                }
            }
        }

        [XmlAttribute]
        public DateTime StartTime
        {
            get
            {
                return startTimeField;
            }
            set
            {
                if (!startTimeField.Equals(value))
                {
                    startTimeField = value;
                    OnPropertyChanged("StartTime");
                }
            }
        }

        [XmlAttribute]
        public DateTime EndTime
        {
            get
            {
                return endTimeField;
            }
            set
            {
                if (!endTimeField.Equals(value))
                {
                    endTimeField = value;
                    OnPropertyChanged("EndTime");
                }
            }
        }

        [XmlAttribute]
        public string Result
        {
            get
            {
                return resultField;
            }
            set
            {
                if (resultField != null)
                {
                    if (!resultField.Equals(value))
                    {
                        resultField = value;
                        OnPropertyChanged("Result");
                    }
                }
                else
                {
                    resultField = value;
                    OnPropertyChanged("Result");
                }
            }
        }

        [XmlAttribute]
        public string LayoutGroup
        {
            get
            {
                return layoutGroupField;
            }
            set
            {
                if (layoutGroupField != null)
                {
                    if (!layoutGroupField.Equals(value))
                    {
                        layoutGroupField = value;
                        OnPropertyChanged("LayoutGroup");
                    }
                }
                else
                {
                    layoutGroupField = value;
                    OnPropertyChanged("LayoutGroup");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public ActionType()
        {
            resultObjectField = new ActionTypeResultObject();
            messageListField = new ObservableCollection<MsgEntryType>();
            errorListField = new ObservableCollection<ErrorEntryType>();
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
