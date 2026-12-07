using BMW.Rheingold.ISTA.CoreFramework.ServiceDialoge;
using System.Collections.ObjectModel;
using System.Runtime.Serialization;

namespace BMW.Rheingold.Module.ISTA
{
    [DataContract]
    public abstract class MesswertanzeigeModel : ServiceDialogModelBase
    {
        [DataMember]
        private readonly MeasuringDisplayData graphData = new MeasuringDisplayData(-1);

        [DataMember]
        private readonly ObservableCollection<MeasuringDisplayData> measuringData = new ObservableCollection<MeasuringDisplayData>();

        [DataMember]
        private bool isRightLegendVisible;

        [DataMember]
        private string meldungstext;

        [DataMember]
        private string titleText;

        public string TitleText
        {
            get
            {
                return titleText;
            }
            set
            {
                if (!object.Equals(titleText, value))
                {
                    titleText = value;
                    OnPropertyChanged("TitleText");
                }
            }
        }

        public string Meldungstext
        {
            get
            {
                return meldungstext;
            }
            set
            {
                if (!object.Equals(meldungstext, value))
                {
                    meldungstext = value;
                    OnPropertyChanged("Meldungstext");
                }
            }
        }

        public ObservableCollection<MeasuringDisplayData> MeasuringData => measuringData;

        public bool IsRightLegendVisible
        {
            get
            {
                return isRightLegendVisible;
            }
            set
            {
                if (!object.Equals(isRightLegendVisible, value))
                {
                    isRightLegendVisible = value;
                    OnPropertyChanged("IsRightLegendVisible");
                }
            }
        }

        public MeasuringDisplayData GraphData => graphData;
    }
}
