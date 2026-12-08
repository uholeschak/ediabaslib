using BMW.Rheingold.CoreFramework.Contracts.Programming;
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
    public class ProgrammingActionType : INotifyPropertyChanged
    {
        private ObservableCollection<ProgrammingActionTypeText> textField;

        private string commentField;

        private ObservableCollection<ProgrammingActionTypeDescription> descriptionsField;

        private EcuIdentForActionType ecuField;

        private ObservableCollection<ProgrammingActionTypeChannel> iChannelListField;

        private string protocolField;

        private string actionAddedField;

        private ObservableCollection<ProgrammingActionTypeEscalationStep> escalationField;

        private ObservableCollection<SwiActionType> swiActionField;

        private string orderNumberField;

        private string nameField;

        private ActionresultType actionresultField;

        private string reasonField;

        private string idField;

        private string triesField;

        private DateTime startTimeField;

        private bool startTimeFieldSpecified;

        private DateTime endTimeField;

        private bool endTimeFieldSpecified;

        private string isarIdField;

        private bool visibleField;

        private ProgrammingActionTypeCategory categoryField;

        [XmlElement("Text")]
        public ObservableCollection<ProgrammingActionTypeText> Text
        {
            get
            {
                return textField;
            }
            set
            {
                if (textField != null)
                {
                    if (!textField.Equals(value))
                    {
                        textField = value;
                        OnPropertyChanged("Text");
                    }
                }
                else
                {
                    textField = value;
                    OnPropertyChanged("Text");
                }
            }
        }

        public string Comment
        {
            get
            {
                return commentField;
            }
            set
            {
                if (commentField != null)
                {
                    if (!commentField.Equals(value))
                    {
                        commentField = value;
                        OnPropertyChanged("Comment");
                    }
                }
                else
                {
                    commentField = value;
                    OnPropertyChanged("Comment");
                }
            }
        }

        [XmlArrayItem("Description", IsNullable = false)]
        public ObservableCollection<ProgrammingActionTypeDescription> Descriptions
        {
            get
            {
                return descriptionsField;
            }
            set
            {
                if (descriptionsField != null)
                {
                    if (!descriptionsField.Equals(value))
                    {
                        descriptionsField = value;
                        OnPropertyChanged("Descriptions");
                    }
                }
                else
                {
                    descriptionsField = value;
                    OnPropertyChanged("Descriptions");
                }
            }
        }

        public EcuIdentForActionType Ecu
        {
            get
            {
                return ecuField;
            }
            set
            {
                if (ecuField != null)
                {
                    if (!ecuField.Equals(value))
                    {
                        ecuField = value;
                        OnPropertyChanged("Ecu");
                    }
                }
                else
                {
                    ecuField = value;
                    OnPropertyChanged("Ecu");
                }
            }
        }

        [XmlArrayItem("Channel", IsNullable = false)]
        public ObservableCollection<ProgrammingActionTypeChannel> IChannelList
        {
            get
            {
                return iChannelListField;
            }
            set
            {
                if (iChannelListField != null)
                {
                    if (!iChannelListField.Equals(value))
                    {
                        iChannelListField = value;
                        OnPropertyChanged("IChannelList");
                    }
                }
                else
                {
                    iChannelListField = value;
                    OnPropertyChanged("IChannelList");
                }
            }
        }

        public string Protocol
        {
            get
            {
                return protocolField;
            }
            set
            {
                if (protocolField != null)
                {
                    if (!protocolField.Equals(value))
                    {
                        protocolField = value;
                        OnPropertyChanged("Protocol");
                    }
                }
                else
                {
                    protocolField = value;
                    OnPropertyChanged("Protocol");
                }
            }
        }

        public string ActionAdded
        {
            get
            {
                return actionAddedField;
            }
            set
            {
                if (actionAddedField != null)
                {
                    if (!actionAddedField.Equals(value))
                    {
                        actionAddedField = value;
                        OnPropertyChanged("ActionAdded");
                    }
                }
                else
                {
                    actionAddedField = value;
                    OnPropertyChanged("ActionAdded");
                }
            }
        }

        [XmlArrayItem("EscalationStep", IsNullable = false)]
        public ObservableCollection<ProgrammingActionTypeEscalationStep> Escalation
        {
            get
            {
                return escalationField;
            }
            set
            {
                if (escalationField != null)
                {
                    if (!escalationField.Equals(value))
                    {
                        escalationField = value;
                        OnPropertyChanged("Escalation");
                    }
                }
                else
                {
                    escalationField = value;
                    OnPropertyChanged("Escalation");
                }
            }
        }

        [XmlElement("SwiAction")]
        public ObservableCollection<SwiActionType> SwiAction
        {
            get
            {
                return swiActionField;
            }
            set
            {
                if (swiActionField != null)
                {
                    if (!swiActionField.Equals(value))
                    {
                        swiActionField = value;
                        OnPropertyChanged("SwiAction");
                    }
                }
                else
                {
                    swiActionField = value;
                    OnPropertyChanged("SwiAction");
                }
            }
        }

        public string OrderNumber
        {
            get
            {
                return orderNumberField;
            }
            set
            {
                if (orderNumberField != null)
                {
                    if (!orderNumberField.Equals(value))
                    {
                        orderNumberField = value;
                        OnPropertyChanged("OrderNumber");
                    }
                }
                else
                {
                    orderNumberField = value;
                    OnPropertyChanged("OrderNumber");
                }
            }
        }

        [XmlAttribute]
        public string Name
        {
            get
            {
                return nameField;
            }
            set
            {
                if (nameField != null)
                {
                    if (!nameField.Equals(value))
                    {
                        nameField = value;
                        OnPropertyChanged("Name");
                    }
                }
                else
                {
                    nameField = value;
                    OnPropertyChanged("Name");
                }
            }
        }

        [XmlAttribute]
        public ActionresultType Actionresult
        {
            get
            {
                return actionresultField;
            }
            set
            {
                if (!actionresultField.Equals(value))
                {
                    actionresultField = value;
                    OnPropertyChanged("Actionresult");
                }
            }
        }

        [XmlAttribute]
        public string Reason
        {
            get
            {
                return reasonField;
            }
            set
            {
                if (reasonField != null)
                {
                    if (!reasonField.Equals(value))
                    {
                        reasonField = value;
                        OnPropertyChanged("Reason");
                    }
                }
                else
                {
                    reasonField = value;
                    OnPropertyChanged("Reason");
                }
            }
        }

        [XmlAttribute]
        public string Id
        {
            get
            {
                return idField;
            }
            set
            {
                if (idField != null)
                {
                    if (!idField.Equals(value))
                    {
                        idField = value;
                        OnPropertyChanged("Id");
                    }
                }
                else
                {
                    idField = value;
                    OnPropertyChanged("Id");
                }
            }
        }

        [XmlAttribute(DataType = "integer")]
        public string Tries
        {
            get
            {
                return triesField;
            }
            set
            {
                if (triesField != null)
                {
                    if (!triesField.Equals(value))
                    {
                        triesField = value;
                        OnPropertyChanged("Tries");
                    }
                }
                else
                {
                    triesField = value;
                    OnPropertyChanged("Tries");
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

        [XmlIgnore]
        public bool StartTimeSpecified
        {
            get
            {
                return startTimeFieldSpecified;
            }
            set
            {
                if (!startTimeFieldSpecified.Equals(value))
                {
                    startTimeFieldSpecified = value;
                    OnPropertyChanged("StartTimeSpecified");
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

        [XmlIgnore]
        public bool EndTimeSpecified
        {
            get
            {
                return endTimeFieldSpecified;
            }
            set
            {
                if (!endTimeFieldSpecified.Equals(value))
                {
                    endTimeFieldSpecified = value;
                    OnPropertyChanged("EndTimeSpecified");
                }
            }
        }

        [XmlAttribute]
        public string IsarId
        {
            get
            {
                return isarIdField;
            }
            set
            {
                if (isarIdField != null)
                {
                    if (!isarIdField.Equals(value))
                    {
                        isarIdField = value;
                        OnPropertyChanged("IsarId");
                    }
                }
                else
                {
                    isarIdField = value;
                    OnPropertyChanged("IsarId");
                }
            }
        }

        [XmlAttribute]
        public bool Visible
        {
            get
            {
                return visibleField;
            }
            set
            {
                if (!visibleField.Equals(value))
                {
                    visibleField = value;
                    OnPropertyChanged("Visible");
                }
            }
        }

        [XmlAttribute]
        public ProgrammingActionTypeCategory Category
        {
            get
            {
                return categoryField;
            }
            set
            {
                if (!categoryField.Equals(value))
                {
                    categoryField = value;
                    OnPropertyChanged("Category");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public ProgrammingActionType()
        {
            swiActionField = new ObservableCollection<SwiActionType>();
            escalationField = new ObservableCollection<ProgrammingActionTypeEscalationStep>();
            iChannelListField = new ObservableCollection<ProgrammingActionTypeChannel>();
            ecuField = new EcuIdentForActionType();
            descriptionsField = new ObservableCollection<ProgrammingActionTypeDescription>();
            textField = new ObservableCollection<ProgrammingActionTypeText>();
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
