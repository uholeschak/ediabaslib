using BMW.Rheingold.CoreFramework.Contracts.FASTA;
using BMW.Rheingold.CoreFramework.DatabaseProvider;
using BMW.Rheingold.CoreFramework.Localization;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Xml.Serialization;
using BMW.Rheingold.CoreFramework.Contracts;
using PsdzClient;

namespace BMW.Rheingold.CoreFramework.Operation
{
    public class TestPlanType : INotifyPropertyChanged
    {
        private Vehicle vehicle;
        private ObservableCollection<TestPlanItem> itemField;
        private SynchronizedCollection<TestPlanItemDiagObject> testPlanDiagObjectField;
        private object lockObject = new object ();
        private readonly List<FaultFilter> faultFilters = new List<FaultFilter>();
        private bool selectedFaultsMode;
        private ObservableCollection<TestPlanItem> eslItems = new ObservableCollection<TestPlanItem>();
        private ConcurrentDictionary<decimal, string> diagnosticPathCache = new ConcurrentDictionary<decimal, string>();
        public ObservableCollection<TestPlanItem> Item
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

        public SynchronizedCollection<TestPlanItemDiagObject> TestPlanDiagObject
        {
            get
            {
                return testPlanDiagObjectField;
            }

            set
            {
                if (testPlanDiagObjectField != null)
                {
                    if (!testPlanDiagObjectField.Equals(value))
                    {
                        testPlanDiagObjectField = value;
                        OnPropertyChanged("TestPlanDiagObject");
                    }
                }
                else
                {
                    testPlanDiagObjectField = value;
                    OnPropertyChanged("TestPlanDiagObject");
                }
            }
        }

        public object LockObject => lockObject;
        public bool IsCalculated { get; set; }

        [XmlIgnore]
        public bool FastaOn { get; set; }

        [XmlIgnore]
        public bool SelectedFaultsMode
        {
            get
            {
                return selectedFaultsMode;
            }

            set
            {
                if (selectedFaultsMode != value)
                {
                    selectedFaultsMode = value;
                    OnPropertyChanged("SelectedFaultsMode");
                }
            }
        }

        public ObservableCollection<TestPlanItem> ESLItems
        {
            get
            {
                return eslItems;
            }

            set
            {
                if (eslItems != value)
                {
                    eslItems = value;
                    OnPropertyChanged("ESLItems");
                }
            }
        }

        [XmlIgnore]
        public Fault PatternLocalizationSelectedFault { get; set; }

        [XmlIgnore]
        public IList<FaultFilter> FilterList => faultFilters;

        public event PropertyChangedEventHandler PropertyChanged;
        public TestPlanType() : this(null)
        {
        }

        public TestPlanType(Vehicle vehicle = null)
        {
            testPlanDiagObjectField = new SynchronizedCollection<TestPlanItemDiagObject>();
            itemField = new ObservableCollection<TestPlanItem>();
            this.vehicle = vehicle;
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        [PreserveSource(Hint = "IDatabaseProvider replaced", SignatureModified = true)]
        public void FillAfterDeserialization(PsdzDatabase database, IInfoObjectFactory factory, IFFMDynamicResolver ffmResolver)
        {
            if (Empty())
            {
                return;
            }

            ObservableCollection<TestPlanItem> item = Item;
            Item = new ObservableCollectionEx<TestPlanItem>();
            ESLItems = new ObservableCollection<TestPlanItem>();
            foreach (TestPlanItem item2 in (IEnumerable<TestPlanItem>)item)
            {
                //[-] XEP_DIAGNOSISOBJECTSEX diagObj = ((!(item2.ParentDiagObjID == -1m)) ? database.GetDiagObjectById(item2.ParentDiagObjID) : CreateMDiagObj(null));
                //[+] XEP_DIAGNOSISOBJECTSEX diagObj = ((!(item2.ParentDiagObjID == -1m)) ? XepConverter.Convert(database.GetDiagObjectById(item2.ParentDiagObjID.ToString(CultureInfo.InvariantCulture))) : CreateMDiagObj(null));
                XEP_DIAGNOSISOBJECTSEX diagObj = ((!(item2.ParentDiagObjID == -1m)) ? XepConverter.Convert(database.GetDiagObjectById(item2.ParentDiagObjID.ToString(CultureInfo.InvariantCulture))) : CreateMDiagObj(null));
                item2.InfoObjectSource = factory.FillInfoObjectsAfterDeserialization(item2.InfoObjectSource);
                TestPlanItem testPlanItem = AddItem(item2.InfoObjectSource, diagObj, GetDiagObject(item2.ParentDiagObjID).FaultCodeDescription, GetDiagObject(item2.ParentDiagObjID).FaultCodeMileage, ffmResolver);
                if (testPlanItem.DiagParent != null)
                {
                    testPlanItem.DiagParent.MainPriority = GetParentMainPriorityAfterDeserialization(item2.ParentMainPriority);
                }
            }
        }

        public bool IsInTestplan(decimal infoObjId)
        {
            return Item.Any((TestPlanItem item) => item.InfoObjectSource.Id == infoObjId && IsManual(item.DiagParent));
        }

        public typeDiagObjectState? GetItemExecutionState(string identifier)
        {
            return Item.FirstOrDefault((TestPlanItem i) => i.InfoObjectSource.Identifier == identifier)?.InfoObjectSource.State;
        }

        public typeDiagObjectState? GetItemExecutionState(decimal controlId)
        {
            return Item.FirstOrDefault((TestPlanItem i) => i.InfoObjectSource.XepInfoObject.ControlId == (decimal? )controlId)?.InfoObjectSource.State;
        }

        public void AddToTestplan(InfoObject infoObj, IEnumerable<XEP_DIAGNOSISOBJECTSEX> searchTreeNode, IFFMDynamicResolver ffmResolver)
        {
            if (infoObj == null)
            {
                throw new ArgumentNullException("infoObj");
            }

            AddItem(infoObj, CreateMDiagObj(searchTreeNode), new Collection<string>(), new Collection<double>(), ffmResolver);
            FastaOn = true;
        }

        public TestPlanItem AddItem(InfoObject infoObj, XEP_DIAGNOSISOBJECTSEX diagObj, Fault fault, IFFMDynamicResolver ffmResolver)
        {
            string faultDescription = GetFaultDescription(fault);
            double? faultMileage = GetFaultMileage(fault);
            if (faultDescription != null)
            {
                GetOrCreateDiagObject(diagObj.Id, diagObj).Faults.AddIfNotContains(fault);
            }

            return AddItem(infoObj, diagObj, faultDescription, ffmResolver, faultMileage);
        }

        public void AddESLItem(InfoObject infoObject)
        {
            TestPlanItem item = new TestPlanItem(infoObject);
            ESLItems.AddIfNotContains(item);
        }

        public TestPlanItem AddItem(InfoObject infoObj, XEP_DIAGNOSISOBJECTSEX diagObj, string faultDescription, IFFMDynamicResolver ffmResolver, double? faultMileage = null)
        {
            List<string> list = new List<string>();
            if (faultDescription != null)
            {
                list.Add(faultDescription);
            }

            List<double> list2 = new List<double>();
            if (faultMileage.HasValue)
            {
                list2.Add(faultMileage.Value);
            }

            return AddItem(infoObj, diagObj, list, list2, ffmResolver);
        }

        private bool IsManual(XEP_DIAGNOSISOBJECTSEX diagObj)
        {
            return diagObj is ManualDiagObj;
        }

        public TestPlanItem AddItem(InfoObject infoObj, XEP_DIAGNOSISOBJECTSEX diagObj, IList<string> faultDescription, IList<double> faultMileage, IFFMDynamicResolver ffmResolver)
        {
            if (infoObj == null)
            {
                throw new ArgumentNullException("infoObj");
            }

            if (diagObj == null)
            {
                throw new ArgumentNullException("diagObj");
            }

            decimal id = diagObj.Id;
            TestPlanItem testPlanItem = null;
            TestPlanItemDiagObject orCreateDiagObject = GetOrCreateDiagObject(id, diagObj);
            lock (lockObject)
            {
                XEP_DIAGNOSISOBJECTSEX xEP_DIAGNOSISOBJECTSEX = GetXepDiagObject(id);
                if (xEP_DIAGNOSISOBJECTSEX == null)
                {
                    xEP_DIAGNOSISOBJECTSEX = diagObj;
                }

                testPlanItem = GetItem(id, infoObj.Id);
                if (testPlanItem == null)
                {
                    testPlanItem = new TestPlanItem(infoObj, xEP_DIAGNOSISOBJECTSEX, orCreateDiagObject.FaultCodeDescription, orCreateDiagObject.FaultCodeMileage);
                    if (IsManual(diagObj))
                    {
                        Item.Insert(0, testPlanItem);
                    }
                    else
                    {
                        Item.AddIfNotContains(testPlanItem);
                    }
                }
                else if (IsManual(diagObj))
                {
                    Item.RemoveAt(Item.IndexOf(testPlanItem));
                    Item.Insert(0, testPlanItem);
                }

                orCreateDiagObject.FaultCodeDescription.AddRangeIfNotContains(faultDescription);
                orCreateDiagObject.FaultCodeMileage.AddRangeIfNotContains(faultMileage);
            }

            BuildDiagnosticAncestorStructure(testPlanItem, ffmResolver);
            UpdateTestPlanItemWarningLights(testPlanItem, orCreateDiagObject);
            return testPlanItem;
        }

        public IList<XEP_DIAGNOSISOBJECTSEX> GetDiagObjectList()
        {
            List<XEP_DIAGNOSISOBJECTSEX> list = new List<XEP_DIAGNOSISOBJECTSEX>();
            foreach (TestPlanItemDiagObject item in TestPlanDiagObject)
            {
                XEP_DIAGNOSISOBJECTSEX xepDiagObject = GetXepDiagObject(item.ID);
                if (xepDiagObject != null)
                {
                    list.AddIfNotContains(xepDiagObject);
                }
            }

            return list;
        }

        public void Clear()
        {
            IsCalculated = false;
            ObservableCollection<TestPlanItem> observableCollection = new ObservableCollection<TestPlanItem>();
            ObservableCollection<TestPlanItemDiagObject> observableCollection2 = new ObservableCollection<TestPlanItemDiagObject>();
            foreach (TestPlanItem item in Item)
            {
                if (new DiagObjPriority(DiagObjPrioritySymbol.M).Equals(item.DiagParent.MainPriority))
                {
                    observableCollection.Add(item);
                }
            }

            foreach (TestPlanItemDiagObject item2 in TestPlanDiagObject)
            {
                if (string.Equals(item2.MainPriority, "M"))
                {
                    observableCollection2.Add(item2);
                }
            }

            ESLItems.Clear();
            Item.Clear();
            TestPlanDiagObject.Clear();
            Item.AddRange(observableCollection);
            TestPlanDiagObject.AddRange(observableCollection2);
            faultFilters.Clear();
            SelectedFaultsMode = false;
        }

        public bool Empty()
        {
            return Item.Count == 0;
        }

        private TestPlanItem GetItem(decimal diagId, decimal infoObjId)
        {
            foreach (TestPlanItem item in Item)
            {
                if (item.InfoObjectSource.Id == infoObjId && item.ParentDiagObjID == diagId)
                {
                    return item;
                }
            }

            return null;
        }

        private XEP_DIAGNOSISOBJECTSEX CreateMDiagObj(IEnumerable<XEP_DIAGNOSISOBJECTSEX> treeNode)
        {
            XEP_DIAGNOSISOBJECTSEX xEP_DIAGNOSISOBJECTSEX = new ManualDiagObj(treeNode);
            xEP_DIAGNOSISOBJECTSEX.Id = -1m;
            xEP_DIAGNOSISOBJECTSEX.Name = new FormatedData("#ManualSelection").Localize();
            xEP_DIAGNOSISOBJECTSEX.MainPriority = new DiagObjPriority(DiagObjPrioritySymbol.M);
            IList<string> lang = new string[20]
            {
                "de-DE",
                "en-GB",
                "en-US",
                "fr-FR",
                "es-ES",
                "th-TH",
                "tr-TR",
                "el-GR",
                "ja-JP",
                "ru-RU",
                "id-ID",
                "it-IT",
                "nl-NL",
                "pl-PL",
                "cs-CZ",
                "pt-PT",
                "sv-SE",
                "zh-CN",
                "zh-TW",
                "ko-KR"
            }.ToList();
            IList<LocalizedText> list = new FormatedData("#ManualSelection").Localize(lang);
            xEP_DIAGNOSISOBJECTSEX.Title_dede = list[0].TextItem;
            xEP_DIAGNOSISOBJECTSEX.Title_engb = list[1].TextItem;
            xEP_DIAGNOSISOBJECTSEX.Title_enus = list[2].TextItem;
            xEP_DIAGNOSISOBJECTSEX.Title_fr = list[3].TextItem;
            xEP_DIAGNOSISOBJECTSEX.Title_es = list[4].TextItem;
            xEP_DIAGNOSISOBJECTSEX.Title_th = list[5].TextItem;
            xEP_DIAGNOSISOBJECTSEX.Title_tr = list[6].TextItem;
            xEP_DIAGNOSISOBJECTSEX.Title_el = list[7].TextItem;
            xEP_DIAGNOSISOBJECTSEX.Title_ja = list[8].TextItem;
            xEP_DIAGNOSISOBJECTSEX.Title_ru = list[9].TextItem;
            xEP_DIAGNOSISOBJECTSEX.Title_id = list[10].TextItem;
            xEP_DIAGNOSISOBJECTSEX.Title_it = list[11].TextItem;
            xEP_DIAGNOSISOBJECTSEX.Title_nl = list[12].TextItem;
            xEP_DIAGNOSISOBJECTSEX.Title_plpl = list[13].TextItem;
            xEP_DIAGNOSISOBJECTSEX.Title_cscz = list[14].TextItem;
            xEP_DIAGNOSISOBJECTSEX.Title_pt = list[15].TextItem;
            xEP_DIAGNOSISOBJECTSEX.Title_sv = list[16].TextItem;
            xEP_DIAGNOSISOBJECTSEX.Title_zhcn = list[17].TextItem;
            xEP_DIAGNOSISOBJECTSEX.Title_zhtw = list[18].TextItem;
            xEP_DIAGNOSISOBJECTSEX.Title_ko = list[19].TextItem;
            return xEP_DIAGNOSISOBJECTSEX;
        }

        private DiagObjPriority GetParentMainPriorityAfterDeserialization(string prio)
        {
            if (!(prio == "M"))
            {
                if (prio == "F")
                {
                    return new DiagObjPriority(DiagObjPrioritySymbol.F);
                }

                if (decimal.TryParse(prio, out var result))
                {
                    return new DiagObjPriority(result);
                }

                return new DiagObjPriority();
            }

            return new DiagObjPriority(DiagObjPrioritySymbol.M);
        }

        private TestPlanItemDiagObject GetDiagObject(decimal id)
        {
            lock (LockObject)
            {
                return TestPlanDiagObject.FirstOrDefault((TestPlanItemDiagObject x) => x.ID == id);
            }
        }

        private TestPlanItemDiagObject GetOrCreateDiagObject(decimal diagId, XEP_DIAGNOSISOBJECTSEX diagObj)
        {
            lock (LockObject)
            {
                TestPlanItemDiagObject testPlanItemDiagObject = GetDiagObject(diagId);
                if (testPlanItemDiagObject == null)
                {
                    testPlanItemDiagObject = new TestPlanItemDiagObject(diagId);
                    lock (testPlanItemDiagObject.LockObj)
                    {
                        if (IsManual(diagObj))
                        {
                            testPlanItemDiagObject.MainPriority = "M";
                            TestPlanDiagObject.Insert(0, testPlanItemDiagObject);
                        }
                        else
                        {
                            TestPlanDiagObject.Add(testPlanItemDiagObject);
                        }
                    }
                }

                return testPlanItemDiagObject;
            }
        }

        private void UpdateTestPlanItemWarningLights(TestPlanItem item, TestPlanItemDiagObject diagObject)
        {
            if (item == null || diagObject == null)
            {
                return;
            }

            IEnumerable<Fault> enumerable = diagObject?.Faults?.Where((Fault x) => x.DTC != null && x.DTC.StateWarningLight > 0);
            if (enumerable != null)
            {
                List<int> list = enumerable.Select((Fault x) => x.DTC.StateWarningLight).Distinct().ToList();
                if (list != null && list.Count > 0)
                {
                    item.WarningLights.AddRangeIfNotContains(list);
                }
            }
        }

        public XEP_DIAGNOSISOBJECTSEX GetXepDiagObject(decimal id)
        {
            return Item.FirstOrDefault((TestPlanItem x) => x.DiagParent.Id == id)?.DiagParent;
        }

        private string GetFaultDescription(Fault fault)
        {
            if (string.IsNullOrEmpty(fault.DTC?.FortAsHexString) && !string.IsNullOrEmpty(fault.FaultLabel))
            {
                return fault.FaultLabel;
            }

            if (!string.IsNullOrEmpty(fault.DTC?.FortAsHexString) && !string.IsNullOrEmpty(fault.FaultLabel))
            {
                return fault.DTC.FortAsHexString + "  " + fault.FaultLabel;
            }

            return null;
        }

        private double? GetFaultMileage(Fault fault)
        {
            if (fault.DTC.IsVirtual)
            {
                return fault.DTC.Mileage * 1000.0;
            }

            if (fault.DTC.F_UW_KM.HasValue)
            {
                return fault.DTC.F_UW_KM.Value;
            }

            return null;
        }

        private void BuildDiagnosticAncestorStructure(TestPlanItem item, IFFMDynamicResolver ffmResolver)
        {
            if (!string.IsNullOrWhiteSpace(item.DiagnosticPath))
            {
                return;
            }

            XEP_DIAGNOSISOBJECTSEX xEP_DIAGNOSISOBJECTSEX = item.DiagParent;
            if (!ConfigSettings.getConfigStringAsBoolean("BMW.Rheingold.Diagnostics.TestPlan.ShowFullDiagnosticPath", defaultValue: true))
            {
                item.DiagnosticPath = xEP_DIAGNOSISOBJECTSEX.Title;
                return;
            }

            decimal? controlId = xEP_DIAGNOSISOBJECTSEX.ControlId;
            string diagnosticPathFromCache = GetDiagnosticPathFromCache(controlId);
            if (!string.IsNullOrEmpty(diagnosticPathFromCache))
            {
                item.DiagnosticPath = diagnosticPathFromCache;
                return;
            }

            try
            {
                List<string> list = new List<string>
                {
                    xEP_DIAGNOSISOBJECTSEX.Title
                };
                while (true)
                {
                    //[-] ICollection<XEP_DIAGNOSISOBJECTSEX> parentDiagObjects = DatabaseProviderFactory.Instance.GetParentDiagObjects(xEP_DIAGNOSISOBJECTSEX, vehicle, ffmResolver, getHidden: false);
                    //[+] ICollection<XEP_DIAGNOSISOBJECTSEX> parentDiagObjects = XepConverter.Convert(ClientContext.GetDatabase(vehicle)?.GetParentDiagObjects(xEP_DIAGNOSISOBJECTSEX, vehicle, ffmResolver, getHidden: false));
                    ICollection<XEP_DIAGNOSISOBJECTSEX> parentDiagObjects = XepConverter.Convert(ClientContext.GetDatabase(vehicle)?.GetParentDiagObjects(xEP_DIAGNOSISOBJECTSEX, vehicle, ffmResolver, getHidden: false));
                    if (!parentDiagObjects.Any())
                    {
                        break;
                    }

                    if (parentDiagObjects.Count > 1)
                    {
                        Log.Info(Log.CurrentMethod(), "Test plan item: '" + item.InfoObjectSource.Title + "' does not have a unique diagnostic root path.");
                        Log.Debug(Log.CurrentMethod(), "Paths: " + string.Join(" > ", list) + " --> " + string.Join(" / ", parentDiagObjects.Select((XEP_DIAGNOSISOBJECTSEX p) => p.Title)));
                        item.DiagnosticPath = item.DiagParent.Title;
                        return;
                    }

                    xEP_DIAGNOSISOBJECTSEX = parentDiagObjects.First();
                    list.Add(xEP_DIAGNOSISOBJECTSEX.Title);
                }

                if (list.Count > 1)
                {
                    list.RemoveAt(list.Count - 1);
                }

                item.DiagnosticPath = string.Join(" > ", list);
            }
            finally
            {
                StoreDiagnosticPathInCache(controlId, item.DiagnosticPath);
            }
        }

        private string GetDiagnosticPathFromCache(decimal? controlId)
        {
            string value = null;
            if (controlId.HasValue)
            {
                diagnosticPathCache.TryGetValue(controlId.Value, out value);
            }

            return value;
        }

        private void StoreDiagnosticPathInCache(decimal? controlId, string ancestors)
        {
            if (controlId.HasValue)
            {
                diagnosticPathCache.TryAdd(controlId.Value, ancestors);
            }
        }
    }
}