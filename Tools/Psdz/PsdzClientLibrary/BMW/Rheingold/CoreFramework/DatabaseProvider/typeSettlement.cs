using BMW.Rheingold.CoreFramework.Contracts.Vehicle;
using System.ComponentModel;

namespace BMW.Rheingold.CoreFramework.DatabaseProvider
{
    public class typeSettlement : INotifyPropertyChanged, ISettlement
    {
        private string customerField;

        private bool? dealerField;

        private bool? serviceInclusiveField;

        private bool? warrantyField;

        public string Customer
        {
            get
            {
                return customerField;
            }
            set
            {
                if (customerField != null)
                {
                    if (!customerField.Equals(value))
                    {
                        customerField = value;
                        OnPropertyChanged("Customer");
                    }
                }
                else
                {
                    customerField = value;
                    OnPropertyChanged("Customer");
                }
            }
        }

        public bool? Dealer
        {
            get
            {
                return dealerField;
            }
            set
            {
                if (dealerField.HasValue)
                {
                    if (!dealerField.Equals(value))
                    {
                        dealerField = value;
                        OnPropertyChanged("Dealer");
                    }
                }
                else
                {
                    dealerField = value;
                    OnPropertyChanged("Dealer");
                }
            }
        }

        public bool? ServiceInclusive
        {
            get
            {
                return serviceInclusiveField;
            }
            set
            {
                if (serviceInclusiveField.HasValue)
                {
                    if (!serviceInclusiveField.Equals(value))
                    {
                        serviceInclusiveField = value;
                        OnPropertyChanged("ServiceInclusive");
                    }
                }
                else
                {
                    serviceInclusiveField = value;
                    OnPropertyChanged("ServiceInclusive");
                }
            }
        }

        public bool? Warranty
        {
            get
            {
                return warrantyField;
            }
            set
            {
                if (warrantyField.HasValue)
                {
                    if (!warrantyField.Equals(value))
                    {
                        warrantyField = value;
                        OnPropertyChanged("Warranty");
                    }
                }
                else
                {
                    warrantyField = value;
                    OnPropertyChanged("Warranty");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
