using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace BMW.Rheingold.CoreFramework.Operation
{
    public class TestPlanCache
    {
        private readonly Lazy<bool> isEnabled = new Lazy<bool>(() => ConfigSettings.GetFeatureEnabledStatus("AutomaticTestPlanCalc").IsActive);

        private bool isCached;

        private int hash;

        private ObservableCollection<TestPlanItem> cachedTestPlanItems;

        public void StoreTestPlanItems(int hash, IEnumerable<TestPlanItem> testPlanItems)
        {
            if (isEnabled.Value && !isCached)
            {
                isCached = true;
                this.hash = hash;
                cachedTestPlanItems = new ObservableCollection<TestPlanItem>(testPlanItems);
            }
        }

        public ObservableCollection<TestPlanItem> GetTestPlanItemsByHash(int hash)
        {
            if (isEnabled.Value && this.hash == hash)
            {
                return cachedTestPlanItems;
            }
            return null;
        }
    }
}
