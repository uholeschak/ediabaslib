using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace BMW.Rheingold.Module.ISTA
{
    internal class ImibGenericServiceDlgUi : UserControl, IComponentConnector
    {
        internal FlowDocumentScrollViewer textScrollViewer;

        private bool _contentLoaded;

        public ImibGenericServiceDlgUi()
        {
            InitializeComponent();
        }

        [DebuggerNonUserCode]
        [GeneratedCode("PresentationBuildTasks", "10.0.14.0")]
        public void InitializeComponent()
        {
            if (!_contentLoaded)
            {
                _contentLoaded = true;
                Uri resourceLocator = new Uri("/RheingoldISTACoreFramework;component/servicedialoge/imibgeneric/imibgenericservicedlgui.xaml", UriKind.Relative);
                Application.LoadComponent(this, resourceLocator);
            }
        }

        [DebuggerNonUserCode]
        [GeneratedCode("PresentationBuildTasks", "10.0.14.0")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        void IComponentConnector.Connect(int connectionId, object target)
        {
            if (connectionId == 1)
            {
                textScrollViewer = (FlowDocumentScrollViewer)target;
            }
            else
            {
                _contentLoaded = true;
            }
        }
    }
}
