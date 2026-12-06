using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.Measurement.Common.Contract;
using System;
using System.Collections.Generic;

namespace BMW.Rheingold.Module.ISTA
{
    internal class IMIB_USB : ISTAServiceDialog
    {
        private IDeviceUsbT usbT;
        private IDeviceImib imibDevice;
        private IDeviceUsbTest usbTest;
        private IDeviceUsbT UsbTDevice
        {
            get
            {
                if (usbT == null)
                {
                    usbT = UsbTestDeviceParent.UsbT;
                    if (usbT == null)
                    {
                        throw new ArgumentNullException("Device.UsbT is not available.");
                    }
                }

                return usbT;
            }
        }

        private IDeviceImib UsbTestDeviceParent
        {
            get
            {
                if (imibDevice == null)
                {
                    imibDevice = MeasurementLauncher.ReserveMeasurementDevice();
                    if (imibDevice == null)
                    {
                        throw new ArgumentNullException("Imib-Device is not available.");
                    }
                }

                return imibDevice;
            }
        }

        private IDeviceUsbTest UsbTestDevice
        {
            get
            {
                if (usbTest == null)
                {
                    if (UsbTestDeviceParent.UsbTest == null)
                    {
                        throw new ArgumentNullException("Device.UsbTest is not available.");
                    }

                    usbTest = UsbTestDeviceParent.UsbTest;
                }

                return usbTest;
            }
        }

        public IMIB_USB(ParameterContainer InParameter)
        {
            if (InParameter != null)
            {
                _globalModuleInParameter = InParameter;
            }

            __handleInParameter();
        }

        public virtual void Prepare()
        {
            Logger.WriteInformation("Prepare called");
        }

        public virtual void Reset()
        {
            Logger.WriteInformation("Reset called");
        }

        public override void Invoke(string method, ParameterContainer inParam, ParameterContainer outParam, ParameterContainer inoutParam)
        {
            if ("Lasttest_Read".Equals(method))
            {
                bool Status = false;
                double Current = 0.0;
                double Voltage = 0.0;
                Lasttest_Read(ref Status, ref Current, ref Voltage);
                outParam.setParameter("Status", Status);
                outParam.setParameter("Current", Current);
                outParam.setParameter("Voltage", Voltage);
            }
            else if ("Lasttest_Reset".Equals(method))
            {
                bool Status2 = false;
                Lasttest_Reset(ref Status2);
                outParam.setParameter("Status", Status2);
            }
            else if ("Lasttest_Setup".Equals(method))
            {
                int current = Convert.ToInt32(inParam.getParameter("Current", 0));
                bool Status3 = false;
                Lasttest_Setup(current, ref Status3);
                outParam.setParameter("Status", Status3);
            }
            else if ("Lasttest_SetupP".Equals(method))
            {
                int current2 = Convert.ToInt32(inParam.getParameter("Current", 0));
                bool Status4 = false;
                Lasttest_SetupP(current2, ref Status4);
                outParam.setParameter("Status", Status4);
            }
            else if ("Lasttest_Start".Equals(method))
            {
                bool Status5 = false;
                Lasttest_Start(ref Status5);
                outParam.setParameter("Status", Status5);
            }
            else if ("Lasttest_Stop".Equals(method))
            {
                bool Status6 = false;
                Lasttest_Stop(ref Status6);
                outParam.setParameter("Status", Status6);
            }
            else if ("Media_Read".Equals(method))
            {
                bool Status7 = false;
                int Progress = 0;
                string Reason = null;
                string Result = null;
                string State = null;
                double Voltage2 = 0.0;
                Media_Read(ref Status7, ref Progress, ref Reason, ref Result, ref State, ref Voltage2);
                outParam.setParameter("Status", Status7);
                outParam.setParameter("Progress", Progress);
                outParam.setParameter("Reason", Reason);
                outParam.setParameter("Result", Result);
                outParam.setParameter("State", State);
                outParam.setParameter("Voltage", Voltage2);
            }
            else if ("Media_Reset".Equals(method))
            {
                bool Status8 = false;
                Media_Reset(ref Status8);
                outParam.setParameter("Status", Status8);
            }
            else if ("Media_Setup".Equals(method))
            {
                ushort vID = Convert.ToUInt16(inParam.getParameter("VID", 5418));
                ushort pID = Convert.ToUInt16(inParam.getParameter("PID", 33457));
                byte deviceClass = Convert.ToByte(inParam.getParameter("DeviceClass", 0));
                byte deviceSubclass = Convert.ToByte(inParam.getParameter("DeviceSubclass", 0));
                byte deviceProtocol = Convert.ToByte(inParam.getParameter("DeviceProtocol", 0));
                byte interfaceClass = Convert.ToByte(inParam.getParameter("InterfaceClass", 0));
                byte interfaceSubclass = Convert.ToByte(inParam.getParameter("InterfaceSubclass", 0));
                byte interfaceProtocol = Convert.ToByte(inParam.getParameter("InterfaceProtocol", 0));
                double minVoltage = Convert.ToDouble(inParam.getParameter("MinVoltage", 4.75));
                ushort current3 = Convert.ToUInt16(inParam.getParameter("Current", 40));
                ushort duration = Convert.ToUInt16(inParam.getParameter("Duration", 110));
                bool Status9 = false;
                Media_Setup(vID, pID, deviceClass, deviceSubclass, deviceProtocol, interfaceClass, interfaceSubclass, interfaceProtocol, minVoltage, current3, duration, ref Status9);
                outParam.setParameter("Status", Status9);
            }
            else if ("Media_Start".Equals(method))
            {
                bool Status10 = false;
                Media_Start(ref Status10);
                outParam.setParameter("Status", Status10);
            }
            else
            {
                if (!"Media_Stop".Equals(method))
                {
                    throw new ServiceDialogMethodUnsupportedException(method);
                }

                bool Status11 = false;
                Media_Stop(ref Status11);
                outParam.setParameter("Status", Status11);
            }
        }

        public virtual void Lasttest_Read(ref bool Status, ref double Current, ref double Voltage)
        {
            int num = 0;
            Logger.WriteInformation("Lasttest_Read called");
            ConfigurationContainer.Deserialize("<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<ConfigurationContainer xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" Name=\"_SpExtract\" MajorVersion=\"1\" MinorVersion=\"0\">\r\n  <Header>\r\n    <Version Major=\"0\" Minor=\"1\" />\r\n    <Adapter Name=\"BMW IMIB\">\r\n      <ClassReference FullClassName=\"IMIBAdapter.IMIB\" Location=\"IMIBAdapter, Version=1.0.7.0, Culture=neutral, PublicKeyToken=null\" />\r\n      <SubDeviceCollection />\r\n    </Adapter>\r\n  </Header>\r\n  <Body TextDictionaryConatinerFileName=\"IMIBAdapter.IMIB.Simple.TextDictionary.xml\" TextDictionaryName=\"IMIBAdapter.IMIB.Simple.Comments\">\r\n    <Configuration Name=\"BMW IMIB_SpExtract\">\r\n      <Parametrization xsi:type=\"SingleChoice\" Name=\"Device\" Title=\"Device\">\r\n        <Children>\r\n          <Node xsi:type=\"All\" Name=\"DMM1\" CommentId=\"9\" TranslationMode=\"DesigntimeOnly\">\r\n            <Children>\r\n              <Node xsi:type=\"Value\" Name=\"Filter\" CommentId=\"1\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <Text>Off</Text>\r\n                </Literal>\r\n                <Constraint xsi:type=\"ValueConstraint\">\r\n                  <Values>\r\n                    <Value>\r\n                      <Text>Off</Text>\r\n                    </Value>\r\n                    <Value>\r\n                      <Text>100Hz</Text>\r\n                    </Value>\r\n                    <Value>\r\n                      <Text>1kHz</Text>\r\n                    </Value>\r\n                    <Value>\r\n                      <Text>10kHz</Text>\r\n                    </Value>\r\n                    <Value>\r\n                      <Text>450kHz</Text>\r\n                    </Value>\r\n                  </Values>\r\n                </Constraint>\r\n              </Node>\r\n              <Node xsi:type=\"SingleChoice\" Name=\"Source\" CommentId=\"2\" TranslationMode=\"DesigntimeOnly\">\r\n                <Children>\r\n                  <Node xsi:type=\"All\" Name=\"Probes1\" Title=\"Tastspitze 1\" TitleId=\"1\" TranslationMode=\"DesigntimeOnly\">\r\n                    <Children>\r\n                      <Node xsi:type=\"SingleChoice\" Name=\"Function\" CommentId=\"4\" TranslationMode=\"DesigntimeOnly\" DefaultChild=\"Voltage\">\r\n                        <Children>\r\n                          <Node xsi:type=\"All\" Name=\"Voltage\" TranslationMode=\"DesigntimeOnly\">\r\n                            <Children>\r\n                              <Node xsi:type=\"Value\" Name=\"Coupling\" CommentId=\"3\" TranslationMode=\"DesigntimeOnly\">\r\n                                <Literal>\r\n                                  <Text>DC</Text>\r\n                                </Literal>\r\n                                <Constraint xsi:type=\"ValueConstraint\">\r\n                                  <Values>\r\n                                    <Value>\r\n                                      <Text>GND</Text>\r\n                                    </Value>\r\n                                    <Value>\r\n                                      <Text>AC</Text>\r\n                                    </Value>\r\n                                    <Value>\r\n                                      <Text>DC</Text>\r\n                                    </Value>\r\n                                  </Values>\r\n                                </Constraint>\r\n                              </Node>\r\n                              <Node xsi:type=\"SingleChoice\" Name=\"Range\" CommentId=\"5\" TranslationMode=\"DesigntimeOnly\" DefaultChild=\"Auto\">\r\n                                <Children>\r\n                                  <Node xsi:type=\"All\" Name=\"Auto\">\r\n                                    <Children />\r\n                                  </Node>\r\n                                </Children>\r\n                              </Node>\r\n                            </Children>\r\n                          </Node>\r\n                        </Children>\r\n                      </Node>\r\n                    </Children>\r\n                  </Node>\r\n                </Children>\r\n              </Node>\r\n              <Node xsi:type=\"Value\" Name=\"Mode\" CommentId=\"7\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <Text>Normal</Text>\r\n                </Literal>\r\n                <Constraint xsi:type=\"ValueConstraint\">\r\n                  <Values>\r\n                    <Value>\r\n                      <Text>Normal</Text>\r\n                    </Value>\r\n                    <Value>\r\n                      <Text>Average</Text>\r\n                    </Value>\r\n                    <Value>\r\n                      <Text>RMS_Norm</Text>\r\n                    </Value>\r\n                    <Value>\r\n                      <Text>RMS_Low</Text>\r\n                    </Value>\r\n                  </Values>\r\n                </Constraint>\r\n              </Node>\r\n            </Children>\r\n          </Node>\r\n        </Children>\r\n      </Parametrization>\r\n      <Run xsi:type=\"SingleChoice\" Name=\"Methods\" Title=\"Methods\">\r\n        <Children>\r\n          <Node xsi:type=\"SingleChoice\" Name=\"Device\">\r\n            <Children>\r\n              <Node xsi:type=\"SingleChoice\" Name=\"USBT\">\r\n                <Children>\r\n                  <Node xsi:type=\"Executable\" Name=\"Read\" Tag=\"USBT\">\r\n                    <Children>\r\n                      <Node xsi:type=\"All\" Name=\"Argument\">\r\n                        <Children>\r\n                          <Node xsi:type=\"Value\" Name=\"ASYN\">\r\n                            <Literal>\r\n                              <Bool>false</Bool>\r\n                            </Literal>\r\n                          </Node>\r\n                        </Children>\r\n                      </Node>\r\n                    </Children>\r\n                  </Node>\r\n                </Children>\r\n              </Node>\r\n            </Children>\r\n          </Node>\r\n        </Children>\r\n      </Run>\r\n    </Configuration>\r\n  </Body>\r\n</ConfigurationContainer>");
            try
            {
                IDictionary<string, object> dictionary = UsbTDevice.Read();
                string value = dictionary["/Result/Result"] as string;
                if ("Passed".Equals(value))
                {
                    Status = true;
                    if (dictionary["/Result/Current"] is float || dictionary["/Result/Current"] is double)
                    {
                        Current = Convert.ToDouble(dictionary["/Result/Current"]);
                    }

                    if (dictionary["/Result/Voltage"] is float || dictionary["/Result/Voltage"] is double)
                    {
                        Voltage = Convert.ToDouble(dictionary["/Result/Voltage"]);
                    }
                }
                else
                {
                    Status = false;
                }
            }
            catch (Exception exception)
            {
                Log.WarningException("IMIB_USB.Lasttest_Read()", exception);
                Status = false;
            }

            Logger.WriteInformation("_ExitIndex is: {0}", num);
        }

        public virtual void Lasttest_Reset(ref bool Status)
        {
            int num = 0;
            Logger.WriteInformation("Lasttest_Reset called");
            try
            {
                UsbTDevice.Reset();
                Status = true;
            }
            catch (Exception exception)
            {
                Log.WarningException("IMIB_USB.Lasttest_Reset()", exception);
                Status = false;
            }

            Logger.WriteInformation("_ExitIndex is: {0}", num);
        }

        public virtual void Lasttest_Setup(int Current, ref bool Status)
        {
            int num = 0;
            Logger.WriteInformation("Lasttest_Setup called");
            try
            {
                UsbTDevice.Current = Current;
                UsbTDevice.Setup();
                Status = true;
            }
            catch (Exception exception)
            {
                Log.WarningException("IMIB_USB.Lasttest_Setup()", exception);
                Status = false;
            }

            Logger.WriteInformation("_ExitIndex is: {0}", num);
        }

        public virtual void Lasttest_SetupP(int Current, ref bool Status)
        {
            int num = 0;
            Logger.WriteInformation("Lasttest_SetupP called");
            try
            {
                UsbTDevice.Current = Current;
                UsbTDevice.SetupP();
                Status = true;
            }
            catch (Exception exception)
            {
                Log.WarningException("IMIB_USB.Lasttest_SetupP()", exception);
                Status = false;
            }

            Logger.WriteInformation("_ExitIndex is: {0}", num);
        }

        public virtual void Lasttest_Start(ref bool Status)
        {
            int num = 0;
            Logger.WriteInformation("Lasttest_Start called");
            try
            {
                UsbTDevice.Start();
            }
            catch (Exception exception)
            {
                Log.WarningException("IMIB_USB.Lasttest_Start()", exception);
                Status = false;
            }

            Logger.WriteInformation("_ExitIndex is: {0}", num);
        }

        public virtual void Lasttest_Stop(ref bool Status)
        {
            int num = 0;
            Logger.WriteInformation("Lasttest_Stop called");
            ConfigurationContainer.Deserialize("<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<ConfigurationContainer xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" Name=\"_SpExtract\" MajorVersion=\"1\" MinorVersion=\"0\">\r\n  <Header>\r\n    <Version Major=\"0\" Minor=\"1\" />\r\n    <Adapter Name=\"BMW IMIB\">\r\n      <ClassReference FullClassName=\"IMIBAdapter.IMIB\" Location=\"IMIBAdapter, Version=1.0.7.0, Culture=neutral, PublicKeyToken=null\" />\r\n      <SubDeviceCollection />\r\n    </Adapter>\r\n  </Header>\r\n  <Body TextDictionaryConatinerFileName=\"IMIBAdapter.IMIB.Simple.TextDictionary.xml\" TextDictionaryName=\"IMIBAdapter.IMIB.Simple.Comments\">\r\n    <Configuration Name=\"BMW IMIB_SpExtract\">\r\n      <Parametrization xsi:type=\"SingleChoice\" Name=\"Device\" Title=\"Device\">\r\n        <Children>\r\n          <Node xsi:type=\"All\" Name=\"DMM1\" CommentId=\"9\" TranslationMode=\"DesigntimeOnly\">\r\n            <Children>\r\n              <Node xsi:type=\"Value\" Name=\"Filter\" CommentId=\"1\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <Text>Off</Text>\r\n                </Literal>\r\n                <Constraint xsi:type=\"ValueConstraint\">\r\n                  <Values>\r\n                    <Value>\r\n                      <Text>Off</Text>\r\n                    </Value>\r\n                    <Value>\r\n                      <Text>100Hz</Text>\r\n                    </Value>\r\n                    <Value>\r\n                      <Text>1kHz</Text>\r\n                    </Value>\r\n                    <Value>\r\n                      <Text>10kHz</Text>\r\n                    </Value>\r\n                    <Value>\r\n                      <Text>450kHz</Text>\r\n                    </Value>\r\n                  </Values>\r\n                </Constraint>\r\n              </Node>\r\n              <Node xsi:type=\"SingleChoice\" Name=\"Source\" CommentId=\"2\" TranslationMode=\"DesigntimeOnly\">\r\n                <Children>\r\n                  <Node xsi:type=\"All\" Name=\"Probes1\" Title=\"Tastspitze 1\" TitleId=\"1\" TranslationMode=\"DesigntimeOnly\">\r\n                    <Children>\r\n                      <Node xsi:type=\"SingleChoice\" Name=\"Function\" CommentId=\"4\" TranslationMode=\"DesigntimeOnly\" DefaultChild=\"Voltage\">\r\n                        <Children>\r\n                          <Node xsi:type=\"All\" Name=\"Voltage\" TranslationMode=\"DesigntimeOnly\">\r\n                            <Children>\r\n                              <Node xsi:type=\"Value\" Name=\"Coupling\" CommentId=\"3\" TranslationMode=\"DesigntimeOnly\">\r\n                                <Literal>\r\n                                  <Text>DC</Text>\r\n                                </Literal>\r\n                                <Constraint xsi:type=\"ValueConstraint\">\r\n                                  <Values>\r\n                                    <Value>\r\n                                      <Text>GND</Text>\r\n                                    </Value>\r\n                                    <Value>\r\n                                      <Text>AC</Text>\r\n                                    </Value>\r\n                                    <Value>\r\n                                      <Text>DC</Text>\r\n                                    </Value>\r\n                                  </Values>\r\n                                </Constraint>\r\n                              </Node>\r\n                              <Node xsi:type=\"SingleChoice\" Name=\"Range\" CommentId=\"5\" TranslationMode=\"DesigntimeOnly\" DefaultChild=\"Auto\">\r\n                                <Children>\r\n                                  <Node xsi:type=\"All\" Name=\"Auto\">\r\n                                    <Children />\r\n                                  </Node>\r\n                                </Children>\r\n                              </Node>\r\n                            </Children>\r\n                          </Node>\r\n                        </Children>\r\n                      </Node>\r\n                    </Children>\r\n                  </Node>\r\n                </Children>\r\n              </Node>\r\n              <Node xsi:type=\"Value\" Name=\"Mode\" CommentId=\"7\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <Text>Normal</Text>\r\n                </Literal>\r\n                <Constraint xsi:type=\"ValueConstraint\">\r\n                  <Values>\r\n                    <Value>\r\n                      <Text>Normal</Text>\r\n                    </Value>\r\n                    <Value>\r\n                      <Text>Average</Text>\r\n                    </Value>\r\n                    <Value>\r\n                      <Text>RMS_Norm</Text>\r\n                    </Value>\r\n                    <Value>\r\n                      <Text>RMS_Low</Text>\r\n                    </Value>\r\n                  </Values>\r\n                </Constraint>\r\n              </Node>\r\n            </Children>\r\n          </Node>\r\n        </Children>\r\n      </Parametrization>\r\n      <Run xsi:type=\"SingleChoice\" Name=\"Methods\" Title=\"Methods\">\r\n        <Children>\r\n          <Node xsi:type=\"SingleChoice\" Name=\"Device\">\r\n            <Children>\r\n              <Node xsi:type=\"SingleChoice\" Name=\"USBT\">\r\n                <Children>\r\n                  <Node xsi:type=\"Executable\" Name=\"Stop\" CommentId=\"63\" TranslationMode=\"DesigntimeOnly\" Tag=\"USBT\">\r\n                    <Children />\r\n                  </Node>\r\n                </Children>\r\n              </Node>\r\n            </Children>\r\n          </Node>\r\n        </Children>\r\n      </Run>\r\n    </Configuration>\r\n  </Body>\r\n</ConfigurationContainer>");
            try
            {
                UsbTDevice.Stop();
            }
            catch (Exception exception)
            {
                Log.WarningException("IMIB_USB.Lasttest_Stop()", exception);
                Status = false;
            }

            Logger.WriteInformation("_ExitIndex is: {0}", num);
        }

        private void RetrieveReadResult(IDictionary<string, object> readResult, out string usbErgebnis, out int progress, out double voltage, out string usbErgebnisResult, out string usbErgebnisReason, out bool Status)
        {
            usbErgebnis = (readResult["/Result/State"] as string) ?? string.Empty;
            progress = 0;
            voltage = double.MinValue;
            Status = true;
            if (readResult["/Result/Progress"] != null)
            {
                try
                {
                    progress = Convert.ToInt32(readResult["/Result/Progress"]);
                }
                catch (Exception exception)
                {
                    Log.ErrorException("ABL_DIT_AG8400_USB_VBGT.RetrieveReadResult()", exception);
                    Status = false;
                }
            }

            if (readResult["/Result/Voltage"] != null)
            {
                try
                {
                    voltage = Convert.ToDouble(readResult["/Result/Voltage"]);
                }
                catch (Exception exception2)
                {
                    Log.ErrorException("ABL_DIT_AG8400_USB_VBGT.RetrieveReadResult()", exception2);
                    Status = false;
                }
            }

            usbErgebnisResult = (readResult["/Result/Result"] as string) ?? string.Empty;
            if ("Failed".Equals(usbErgebnisResult))
            {
                Status = false;
            }

            usbErgebnisReason = (readResult["/Result/Reason"] as string) ?? string.Empty;
            if (readResult.ContainsKey("/Result/UsbSpeed"))
            {
                string text = readResult["/Result/UsbSpeed"] as string;
                if (!string.IsNullOrEmpty(text) && UsbTestDevice.PID == 33456 && text.Trim().StartsWith("Full"))
                {
                    usbErgebnis = "Connecting";
                }
            }
        }

        public virtual void Media_Read(ref bool Status, ref int Progress, ref string Reason, ref string Result, ref string State, ref double Voltage)
        {
            int num = 0;
            Logger.WriteInformation("Media_Read called");
            ConfigurationContainer.Deserialize("<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<ConfigurationContainer xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" Name=\"_SpExtract\" MajorVersion=\"1\" MinorVersion=\"0\">\r\n  <Header>\r\n    <Version Major=\"0\" Minor=\"1\" />\r\n    <Adapter Name=\"BMW IMIB\">\r\n      <ClassReference FullClassName=\"IMIBAdapter.IMIB\" Location=\"IMIBAdapter, Version=1.0.7.0, Culture=neutral, PublicKeyToken=null\" />\r\n      <SubDeviceCollection />\r\n    </Adapter>\r\n  </Header>\r\n  <Body TextDictionaryConatinerFileName=\"IMIBAdapter.IMIB.Simple.TextDictionary.xml\" TextDictionaryName=\"IMIBAdapter.IMIB.Simple.Comments\">\r\n    <Configuration Name=\"BMW IMIB_SpExtract\">\r\n      <Parametrization xsi:type=\"SingleChoice\" Name=\"Device\" Title=\"Device\">\r\n        <Children>\r\n          <Node xsi:type=\"MultipleChoice\" Name=\"USBTest\" CommentId=\"50\" TranslationMode=\"DesigntimeOnly\">\r\n            <Children>\r\n              <Node xsi:type=\"Value\" Name=\"VID\" CommentId=\"37\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <UShort>0</UShort>\r\n                </Literal>\r\n              </Node>\r\n              <Node xsi:type=\"Value\" Name=\"PID\" CommentId=\"38\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <UShort>0</UShort>\r\n                </Literal>\r\n              </Node>\r\n              <Node xsi:type=\"Value\" Name=\"DeviceClass\" CommentId=\"39\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <UByte>0</UByte>\r\n                </Literal>\r\n              </Node>\r\n              <Node xsi:type=\"Value\" Name=\"DeviceSubclass\" CommentId=\"40\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <UByte>0</UByte>\r\n                </Literal>\r\n              </Node>\r\n              <Node xsi:type=\"Value\" Name=\"DeviceProtocol\" CommentId=\"41\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <UByte>0</UByte>\r\n                </Literal>\r\n              </Node>\r\n              <Node xsi:type=\"Value\" Name=\"InterfaceClass\" CommentId=\"42\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <UByte>0</UByte>\r\n                </Literal>\r\n              </Node>\r\n              <Node xsi:type=\"Value\" Name=\"InterfaceSubclass\" CommentId=\"43\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <UByte>0</UByte>\r\n                </Literal>\r\n              </Node>\r\n              <Node xsi:type=\"Value\" Name=\"InterfaceProtocol\" CommentId=\"44\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <UByte>0</UByte>\r\n                </Literal>\r\n              </Node>\r\n              <Node xsi:type=\"Value\" Name=\"Current\" CommentId=\"46\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <UShort>0</UShort>\r\n                </Literal>\r\n                <Constraint xsi:type=\"RangeConstraint\">\r\n                  <Ranges>\r\n                    <Range>\r\n                      <LowerBound>\r\n                        <UShort>0</UShort>\r\n                      </LowerBound>\r\n                      <UpperBound>\r\n                        <UShort>600</UShort>\r\n                      </UpperBound>\r\n                    </Range>\r\n                  </Ranges>\r\n                </Constraint>\r\n                <Unit Name=\"mA\" FactorPrefix=\"m\" Measure=\"Current\" />\r\n              </Node>\r\n              <Node xsi:type=\"Value\" Name=\"Duration\" CommentId=\"47\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <UShort>0</UShort>\r\n                </Literal>\r\n                <Constraint xsi:type=\"RangeConstraint\">\r\n                  <Ranges>\r\n                    <Range>\r\n                      <LowerBound>\r\n                        <UShort>0</UShort>\r\n                      </LowerBound>\r\n                      <UpperBound>\r\n                        <UShort>600</UShort>\r\n                      </UpperBound>\r\n                    </Range>\r\n                  </Ranges>\r\n                </Constraint>\r\n                <Unit Name=\"s\" Measure=\"Time\" />\r\n              </Node>\r\n            </Children>\r\n          </Node>\r\n        </Children>\r\n      </Parametrization>\r\n      <Run xsi:type=\"SingleChoice\" Name=\"Methods\" Title=\"Methods\">\r\n        <Children>\r\n          <Node xsi:type=\"SingleChoice\" Name=\"Device\">\r\n            <Children>\r\n              <Node xsi:type=\"SingleChoice\" Name=\"USBTest\">\r\n                <Children>\r\n                  <Node xsi:type=\"Executable\" Name=\"Read\" CommentId=\"82\" TranslationMode=\"DesigntimeOnly\" Tag=\"USBTest\">\r\n                    <Children />\r\n                  </Node>\r\n                </Children>\r\n              </Node>\r\n            </Children>\r\n          </Node>\r\n        </Children>\r\n      </Run>\r\n    </Configuration>\r\n  </Body>\r\n</ConfigurationContainer>");
            string usbErgebnis = string.Empty;
            string usbErgebnisResult = string.Empty;
            string usbErgebnisReason = string.Empty;
            int progress = int.MinValue;
            double voltage = double.MinValue;
            try
            {
                IDictionary<string, object> readResult = UsbTestDevice.Read();
                RetrieveReadResult(readResult, out usbErgebnis, out progress, out voltage, out usbErgebnisResult, out usbErgebnisReason, out var Status2);
                Status = Status2;
            }
            catch (Exception exception)
            {
                Log.WarningException("Media_Read()", exception);
                Status = false;
            }

            State = usbErgebnis;
            Progress = progress;
            Voltage = voltage;
            Result = usbErgebnisResult;
            Reason = usbErgebnisReason;
            Logger.WriteInformation("_ExitIndex is: {0}", num);
        }

        public virtual void Media_Reset(ref bool Status)
        {
            int num = 0;
            Logger.WriteInformation("Media_Reset called");
            ConfigurationContainer.Deserialize("<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<ConfigurationContainer xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" Name=\"_SpExtract\" MajorVersion=\"1\" MinorVersion=\"0\">\r\n  <Header>\r\n    <Version Major=\"0\" Minor=\"1\" />\r\n    <Adapter Name=\"BMW IMIB\">\r\n      <ClassReference FullClassName=\"IMIBAdapter.IMIB\" Location=\"IMIBAdapter, Version=1.0.7.0, Culture=neutral, PublicKeyToken=null\" />\r\n      <SubDeviceCollection />\r\n    </Adapter>\r\n  </Header>\r\n  <Body TextDictionaryConatinerFileName=\"IMIBAdapter.IMIB.Simple.TextDictionary.xml\" TextDictionaryName=\"IMIBAdapter.IMIB.Simple.Comments\">\r\n    <Configuration Name=\"BMW IMIB_SpExtract\">\r\n      <Parametrization xsi:type=\"SingleChoice\" Name=\"Device\" Title=\"Device\">\r\n        <Children>\r\n          <Node xsi:type=\"MultipleChoice\" Name=\"USBTest\" CommentId=\"50\" TranslationMode=\"DesigntimeOnly\">\r\n            <Children>\r\n              <Node xsi:type=\"Value\" Name=\"VID\" CommentId=\"37\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <UShort>0</UShort>\r\n                </Literal>\r\n              </Node>\r\n              <Node xsi:type=\"Value\" Name=\"PID\" CommentId=\"38\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <UShort>0</UShort>\r\n                </Literal>\r\n              </Node>\r\n              <Node xsi:type=\"Value\" Name=\"DeviceClass\" CommentId=\"39\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <UByte>0</UByte>\r\n                </Literal>\r\n              </Node>\r\n              <Node xsi:type=\"Value\" Name=\"DeviceSubclass\" CommentId=\"40\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <UByte>0</UByte>\r\n                </Literal>\r\n              </Node>\r\n              <Node xsi:type=\"Value\" Name=\"DeviceProtocol\" CommentId=\"41\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <UByte>0</UByte>\r\n                </Literal>\r\n              </Node>\r\n              <Node xsi:type=\"Value\" Name=\"InterfaceClass\" CommentId=\"42\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <UByte>0</UByte>\r\n                </Literal>\r\n              </Node>\r\n              <Node xsi:type=\"Value\" Name=\"InterfaceSubclass\" CommentId=\"43\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <UByte>0</UByte>\r\n                </Literal>\r\n              </Node>\r\n              <Node xsi:type=\"Value\" Name=\"InterfaceProtocol\" CommentId=\"44\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <UByte>0</UByte>\r\n                </Literal>\r\n              </Node>\r\n              <Node xsi:type=\"Value\" Name=\"Current\" CommentId=\"46\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <UShort>0</UShort>\r\n                </Literal>\r\n                <Constraint xsi:type=\"RangeConstraint\">\r\n                  <Ranges>\r\n                    <Range>\r\n                      <LowerBound>\r\n                        <UShort>0</UShort>\r\n                      </LowerBound>\r\n                      <UpperBound>\r\n                        <UShort>600</UShort>\r\n                      </UpperBound>\r\n                    </Range>\r\n                  </Ranges>\r\n                </Constraint>\r\n                <Unit Name=\"mA\" FactorPrefix=\"m\" Measure=\"Current\" />\r\n              </Node>\r\n              <Node xsi:type=\"Value\" Name=\"Duration\" CommentId=\"47\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <UShort>0</UShort>\r\n                </Literal>\r\n                <Constraint xsi:type=\"RangeConstraint\">\r\n                  <Ranges>\r\n                    <Range>\r\n                      <LowerBound>\r\n                        <UShort>0</UShort>\r\n                      </LowerBound>\r\n                      <UpperBound>\r\n                        <UShort>600</UShort>\r\n                      </UpperBound>\r\n                    </Range>\r\n                  </Ranges>\r\n                </Constraint>\r\n                <Unit Name=\"s\" Measure=\"Time\" />\r\n              </Node>\r\n            </Children>\r\n          </Node>\r\n        </Children>\r\n      </Parametrization>\r\n      <Run xsi:type=\"SingleChoice\" Name=\"Methods\" Title=\"Methods\">\r\n        <Children>\r\n          <Node xsi:type=\"SingleChoice\" Name=\"Device\">\r\n            <Children>\r\n              <Node xsi:type=\"SingleChoice\" Name=\"USBTest\">\r\n                <Children>\r\n                  <Node xsi:type=\"Executable\" Name=\"Reset\" CommentId=\"84\" TranslationMode=\"DesigntimeOnly\" Tag=\"USBTest\">\r\n                    <Children />\r\n                  </Node>\r\n                </Children>\r\n              </Node>\r\n            </Children>\r\n          </Node>\r\n        </Children>\r\n      </Run>\r\n    </Configuration>\r\n  </Body>\r\n</ConfigurationContainer>");
            try
            {
                UsbTestDevice.Reset();
            }
            catch (Exception exception)
            {
                Log.WarningException("Media_Reset()", exception);
                Status = false;
            }

            Logger.WriteInformation("_ExitIndex is: {0}", num);
        }

        public virtual void Media_Setup(ushort VID, ushort PID, byte DeviceClass, byte DeviceSubclass, byte DeviceProtocol, byte InterfaceClass, byte InterfaceSubclass, byte InterfaceProtocol, double MinVoltage, ushort Current, ushort Duration, ref bool Status)
        {
            int num = 0;
            Logger.WriteInformation("Media_Setup called");
            ConfigurationContainer.Deserialize("<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<ConfigurationContainer xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" Name=\"_SpExtract\" MajorVersion=\"1\" MinorVersion=\"0\">\r\n  <Header>\r\n    <Version Major=\"0\" Minor=\"1\" />\r\n    <Adapter Name=\"BMW IMIB\">\r\n      <ClassReference FullClassName=\"IMIBAdapter.IMIB\" Location=\"IMIBAdapter, Version=1.0.7.0, Culture=neutral, PublicKeyToken=null\" />\r\n      <SubDeviceCollection />\r\n    </Adapter>\r\n  </Header>\r\n  <Body TextDictionaryConatinerFileName=\"IMIBAdapter.IMIB.Simple.TextDictionary.xml\" TextDictionaryName=\"IMIBAdapter.IMIB.Simple.Comments\">\r\n    <Configuration Name=\"BMW IMIB_SpExtract\">\r\n      <Parametrization xsi:type=\"SingleChoice\" Name=\"Device\" Title=\"Device\">\r\n        <Children>\r\n          <Node xsi:type=\"MultipleChoice\" Name=\"USBTest\" CommentId=\"50\" TranslationMode=\"DesigntimeOnly\">\r\n            <Children>\r\n              <Node xsi:type=\"Value\" Name=\"VID\" CommentId=\"37\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <UShort>5418</UShort>\r\n                </Literal>\r\n              </Node>\r\n              <Node xsi:type=\"Value\" Name=\"PID\" CommentId=\"38\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <UShort>33457</UShort>\r\n                </Literal>\r\n              </Node>\r\n              <Node xsi:type=\"Value\" Name=\"DeviceClass\" CommentId=\"39\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <UByte>0</UByte>\r\n                </Literal>\r\n              </Node>\r\n              <Node xsi:type=\"Value\" Name=\"DeviceSubclass\" CommentId=\"40\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <UByte>0</UByte>\r\n                </Literal>\r\n              </Node>\r\n              <Node xsi:type=\"Value\" Name=\"DeviceProtocol\" CommentId=\"41\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <UByte>0</UByte>\r\n                </Literal>\r\n              </Node>\r\n              <Node xsi:type=\"Value\" Name=\"InterfaceClass\" CommentId=\"42\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <UByte>0</UByte>\r\n                </Literal>\r\n              </Node>\r\n              <Node xsi:type=\"Value\" Name=\"InterfaceSubclass\" CommentId=\"43\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <UByte>0</UByte>\r\n                </Literal>\r\n              </Node>\r\n              <Node xsi:type=\"Value\" Name=\"InterfaceProtocol\" CommentId=\"44\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <UByte>0</UByte>\r\n                </Literal>\r\n              </Node>\r\n              <Node xsi:type=\"Value\" Name=\"MinVoltage\" CommentId=\"45\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <Double>4.75</Double>\r\n                </Literal>\r\n                <Constraint xsi:type=\"RangeConstraint\">\r\n                  <Ranges>\r\n                    <Range>\r\n                      <LowerBound>\r\n                        <Float>0</Float>\r\n                      </LowerBound>\r\n                      <UpperBound>\r\n                        <Float>5</Float>\r\n                      </UpperBound>\r\n                    </Range>\r\n                  </Ranges>\r\n                </Constraint>\r\n                <Unit Name=\"V\" Measure=\"Voltage\" />\r\n              </Node>\r\n              <Node xsi:type=\"Value\" Name=\"Current\" CommentId=\"46\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <UShort>40</UShort>\r\n                </Literal>\r\n                <Constraint xsi:type=\"RangeConstraint\">\r\n                  <Ranges>\r\n                    <Range>\r\n                      <LowerBound>\r\n                        <UShort>0</UShort>\r\n                      </LowerBound>\r\n                      <UpperBound>\r\n                        <UShort>600</UShort>\r\n                      </UpperBound>\r\n                    </Range>\r\n                  </Ranges>\r\n                </Constraint>\r\n                <Unit Name=\"mA\" FactorPrefix=\"m\" Measure=\"Current\" />\r\n              </Node>\r\n              <Node xsi:type=\"Value\" Name=\"Duration\" CommentId=\"47\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <UShort>110</UShort>\r\n                </Literal>\r\n                <Constraint xsi:type=\"RangeConstraint\">\r\n                  <Ranges>\r\n                    <Range>\r\n                      <LowerBound>\r\n                        <UShort>0</UShort>\r\n                      </LowerBound>\r\n                      <UpperBound>\r\n                        <UShort>600</UShort>\r\n                      </UpperBound>\r\n                    </Range>\r\n                  </Ranges>\r\n                </Constraint>\r\n                <Unit Name=\"s\" Measure=\"Time\" />\r\n              </Node>\r\n            </Children>\r\n          </Node>\r\n        </Children>\r\n      </Parametrization>\r\n      <Run xsi:type=\"SingleChoice\" Name=\"Methods\" Title=\"Methods\">\r\n        <Children>\r\n          <Node xsi:type=\"SingleChoice\" Name=\"Device\">\r\n            <Children>\r\n              <Node xsi:type=\"Executable\" Name=\"Status\" Tag=\"Device\">\r\n                <Children />\r\n              </Node>\r\n            </Children>\r\n          </Node>\r\n        </Children>\r\n      </Run>\r\n    </Configuration>\r\n  </Body>\r\n</ConfigurationContainer>").AddParametrizationOverride("/Device/USBTest/PID", PID);
            try
            {
                UsbTestDevice.VID = VID;
                UsbTestDevice.PID = PID;
                UsbTestDevice.DeviceClass = DeviceClass;
                UsbTestDevice.DeviceSubclass = DeviceSubclass;
                UsbTestDevice.DeviceProtocol = DeviceProtocol;
                UsbTestDevice.InterfaceClass = InterfaceClass;
                UsbTestDevice.InterfaceSubclass = InterfaceSubclass;
                UsbTestDevice.InterfaceProtocol = InterfaceProtocol;
                UsbTestDevice.MinVoltage = (float)MinVoltage;
                UsbTestDevice.Current = Current;
                UsbTestDevice.Duration = Duration;
            }
            catch (Exception exception)
            {
                Log.WarningException("Media_Setup()", exception);
                Status = false;
            }

            Logger.WriteInformation("_ExitIndex is: {0}", num);
        }

        public virtual void Media_Start(ref bool Status)
        {
            int num = 0;
            Logger.WriteInformation("Media_Start called");
            ConfigurationContainer.Deserialize("<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<ConfigurationContainer xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" Name=\"_SpExtract\" MajorVersion=\"1\" MinorVersion=\"0\">\r\n  <Header>\r\n    <Version Major=\"0\" Minor=\"1\" />\r\n    <Adapter Name=\"BMW IMIB\">\r\n      <ClassReference FullClassName=\"IMIBAdapter.IMIB\" Location=\"IMIBAdapter, Version=1.0.7.0, Culture=neutral, PublicKeyToken=null\" />\r\n      <SubDeviceCollection />\r\n    </Adapter>\r\n  </Header>\r\n  <Body TextDictionaryConatinerFileName=\"IMIBAdapter.IMIB.Simple.TextDictionary.xml\" TextDictionaryName=\"IMIBAdapter.IMIB.Simple.Comments\">\r\n    <Configuration Name=\"BMW IMIB_SpExtract\">\r\n      <Parametrization xsi:type=\"SingleChoice\" Name=\"Device\" Title=\"Device\">\r\n        <Children>\r\n          <Node xsi:type=\"MultipleChoice\" Name=\"USBTest\" CommentId=\"50\" TranslationMode=\"DesigntimeOnly\">\r\n            <Children>\r\n              <Node xsi:type=\"Value\" Name=\"VID\" CommentId=\"37\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <UShort>5418</UShort>\r\n                </Literal>\r\n              </Node>\r\n              <Node xsi:type=\"Value\" Name=\"PID\" CommentId=\"38\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <UShort>33458</UShort>\r\n                </Literal>\r\n              </Node>\r\n              <Node xsi:type=\"Value\" Name=\"DeviceClass\" CommentId=\"39\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <UByte>0</UByte>\r\n                </Literal>\r\n              </Node>\r\n              <Node xsi:type=\"Value\" Name=\"DeviceSubclass\" CommentId=\"40\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <UByte>0</UByte>\r\n                </Literal>\r\n              </Node>\r\n              <Node xsi:type=\"Value\" Name=\"DeviceProtocol\" CommentId=\"41\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <UByte>0</UByte>\r\n                </Literal>\r\n              </Node>\r\n              <Node xsi:type=\"Value\" Name=\"InterfaceClass\" CommentId=\"42\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <UByte>0</UByte>\r\n                </Literal>\r\n              </Node>\r\n              <Node xsi:type=\"Value\" Name=\"InterfaceSubclass\" CommentId=\"43\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <UByte>0</UByte>\r\n                </Literal>\r\n              </Node>\r\n              <Node xsi:type=\"Value\" Name=\"InterfaceProtocol\" CommentId=\"44\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <UByte>0</UByte>\r\n                </Literal>\r\n              </Node>\r\n              <Node xsi:type=\"Value\" Name=\"Current\" CommentId=\"46\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <UShort>40</UShort>\r\n                </Literal>\r\n                <Constraint xsi:type=\"RangeConstraint\">\r\n                  <Ranges>\r\n                    <Range>\r\n                      <LowerBound>\r\n                        <UShort>0</UShort>\r\n                      </LowerBound>\r\n                      <UpperBound>\r\n                        <UShort>600</UShort>\r\n                      </UpperBound>\r\n                    </Range>\r\n                  </Ranges>\r\n                </Constraint>\r\n                <Unit Name=\"mA\" FactorPrefix=\"m\" Measure=\"Current\" />\r\n              </Node>\r\n              <Node xsi:type=\"Value\" Name=\"Duration\" CommentId=\"47\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <UShort>5000</UShort>\r\n                </Literal>\r\n                <Constraint xsi:type=\"RangeConstraint\">\r\n                  <Ranges>\r\n                    <Range>\r\n                      <LowerBound>\r\n                        <UShort>0</UShort>\r\n                      </LowerBound>\r\n                      <UpperBound>\r\n                        <UShort>600</UShort>\r\n                      </UpperBound>\r\n                    </Range>\r\n                  </Ranges>\r\n                </Constraint>\r\n                <Unit Name=\"s\" Measure=\"Time\" />\r\n              </Node>\r\n            </Children>\r\n          </Node>\r\n        </Children>\r\n      </Parametrization>\r\n      <Run xsi:type=\"SingleChoice\" Name=\"Methods\" Title=\"Methods\">\r\n        <Children>\r\n          <Node xsi:type=\"SingleChoice\" Name=\"Device\">\r\n            <Children>\r\n              <Node xsi:type=\"SingleChoice\" Name=\"USBTest\">\r\n                <Children>\r\n                  <Node xsi:type=\"Executable\" Name=\"Start\" CommentId=\"81\" TranslationMode=\"DesigntimeOnly\" Tag=\"USBTest\">\r\n                    <Children />\r\n                  </Node>\r\n                </Children>\r\n              </Node>\r\n            </Children>\r\n          </Node>\r\n        </Children>\r\n      </Run>\r\n    </Configuration>\r\n  </Body>\r\n</ConfigurationContainer>");
            try
            {
                UsbTestDevice.Start();
            }
            catch (Exception exception)
            {
                Log.WarningException("Media_Start()", exception);
                Status = false;
            }

            Logger.WriteInformation("_ExitIndex is: {0}", num);
        }

        public virtual void Media_Stop(ref bool Status)
        {
            int num = 0;
            Logger.WriteInformation("Media_Stop called");
            ConfigurationContainer.Deserialize("<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<ConfigurationContainer xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" Name=\"_SpExtract\" MajorVersion=\"1\" MinorVersion=\"0\">\r\n  <Header>\r\n    <Version Major=\"0\" Minor=\"1\" />\r\n    <Adapter Name=\"BMW IMIB\">\r\n      <ClassReference FullClassName=\"IMIBAdapter.IMIB\" Location=\"IMIBAdapter, Version=1.0.7.0, Culture=neutral, PublicKeyToken=null\" />\r\n      <SubDeviceCollection />\r\n    </Adapter>\r\n  </Header>\r\n  <Body TextDictionaryConatinerFileName=\"IMIBAdapter.IMIB.Simple.TextDictionary.xml\" TextDictionaryName=\"IMIBAdapter.IMIB.Simple.Comments\">\r\n    <Configuration Name=\"BMW IMIB_SpExtract\">\r\n      <Parametrization xsi:type=\"SingleChoice\" Name=\"Device\" Title=\"Device\">\r\n        <Children>\r\n          <Node xsi:type=\"MultipleChoice\" Name=\"USBTest\" CommentId=\"50\" TranslationMode=\"DesigntimeOnly\">\r\n            <Children>\r\n              <Node xsi:type=\"Value\" Name=\"VID\" CommentId=\"37\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <UShort>0</UShort>\r\n                </Literal>\r\n              </Node>\r\n              <Node xsi:type=\"Value\" Name=\"PID\" CommentId=\"38\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <UShort>0</UShort>\r\n                </Literal>\r\n              </Node>\r\n              <Node xsi:type=\"Value\" Name=\"DeviceClass\" CommentId=\"39\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <UByte>0</UByte>\r\n                </Literal>\r\n              </Node>\r\n              <Node xsi:type=\"Value\" Name=\"DeviceSubclass\" CommentId=\"40\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <UByte>0</UByte>\r\n                </Literal>\r\n              </Node>\r\n              <Node xsi:type=\"Value\" Name=\"DeviceProtocol\" CommentId=\"41\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <UByte>0</UByte>\r\n                </Literal>\r\n              </Node>\r\n              <Node xsi:type=\"Value\" Name=\"InterfaceClass\" CommentId=\"42\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <UByte>0</UByte>\r\n                </Literal>\r\n              </Node>\r\n              <Node xsi:type=\"Value\" Name=\"InterfaceSubclass\" CommentId=\"43\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <UByte>0</UByte>\r\n                </Literal>\r\n              </Node>\r\n              <Node xsi:type=\"Value\" Name=\"InterfaceProtocol\" CommentId=\"44\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <UByte>0</UByte>\r\n                </Literal>\r\n              </Node>\r\n              <Node xsi:type=\"Value\" Name=\"Current\" CommentId=\"46\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <UShort>0</UShort>\r\n                </Literal>\r\n                <Constraint xsi:type=\"RangeConstraint\">\r\n                  <Ranges>\r\n                    <Range>\r\n                      <LowerBound>\r\n                        <UShort>0</UShort>\r\n                      </LowerBound>\r\n                      <UpperBound>\r\n                        <UShort>600</UShort>\r\n                      </UpperBound>\r\n                    </Range>\r\n                  </Ranges>\r\n                </Constraint>\r\n                <Unit Name=\"mA\" FactorPrefix=\"m\" Measure=\"Current\" />\r\n              </Node>\r\n              <Node xsi:type=\"Value\" Name=\"Duration\" CommentId=\"47\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <UShort>0</UShort>\r\n                </Literal>\r\n                <Constraint xsi:type=\"RangeConstraint\">\r\n                  <Ranges>\r\n                    <Range>\r\n                      <LowerBound>\r\n                        <UShort>0</UShort>\r\n                      </LowerBound>\r\n                      <UpperBound>\r\n                        <UShort>600</UShort>\r\n                      </UpperBound>\r\n                    </Range>\r\n                  </Ranges>\r\n                </Constraint>\r\n                <Unit Name=\"s\" Measure=\"Time\" />\r\n              </Node>\r\n            </Children>\r\n          </Node>\r\n        </Children>\r\n      </Parametrization>\r\n      <Run xsi:type=\"SingleChoice\" Name=\"Methods\" Title=\"Methods\">\r\n        <Children>\r\n          <Node xsi:type=\"SingleChoice\" Name=\"Device\">\r\n            <Children>\r\n              <Node xsi:type=\"SingleChoice\" Name=\"USBTest\">\r\n                <Children>\r\n                  <Node xsi:type=\"Executable\" Name=\"Stop\" CommentId=\"83\" TranslationMode=\"DesigntimeOnly\" Tag=\"USBTest\">\r\n                    <Children />\r\n                  </Node>\r\n                </Children>\r\n              </Node>\r\n            </Children>\r\n          </Node>\r\n        </Children>\r\n      </Run>\r\n    </Configuration>\r\n  </Body>\r\n</ConfigurationContainer>");
            try
            {
                UsbTestDevice.Stop();
            }
            catch (Exception exception)
            {
                Log.WarningException("Media_Stop()", exception);
                Status = false;
            }

            Logger.WriteInformation("_ExitIndex is: {0}", num);
        }
    }
}