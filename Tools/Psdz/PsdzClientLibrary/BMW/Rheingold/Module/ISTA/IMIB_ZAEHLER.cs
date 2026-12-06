using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.ISTA.CoreFramework;
using BMW.Rheingold.Measurement.Common;
using BMW.Rheingold.Measurement.Common.Contract;
using System;
using System.Collections.Generic;

namespace BMW.Rheingold.Module.ISTA
{
    internal class IMIB_ZAEHLER : ISTAServiceDialog
    {
        private IDeviceCnt cnt;

        private IDeviceCnt CtnDevice
        {
            get
            {
                if (cnt == null)
                {
                    if (base.MeasurementLauncher == null)
                    {
                        throw new ArgumentNullException("Measurementlauncher is not available.");
                    }
                    IDeviceImib deviceImib = base.MeasurementLauncher.ReserveMeasurementDevice();
                    if (deviceImib == null)
                    {
                        throw new ArgumentNullException("No IMIB device is not available.");
                    }
                    cnt = deviceImib.Cnt;
                    if (cnt == null)
                    {
                        throw new ArgumentNullException("Counter device not available.");
                    }
                }
                return cnt;
            }
        }

        public IMIB_ZAEHLER(ParameterContainer InParameter)
        {
            if (InParameter != null)
            {
                _globalModuleInParameter = InParameter;
            }
            __handleInParameter();
        }

        public virtual void Prepare()
        {
        }

        public virtual void Reset()
        {
        }

        public override void Invoke(string method, ParameterContainer inParam, ParameterContainer outParam, ParameterContainer inoutParam)
        {
            if ("Zahlermessung".Equals(method))
            {
                int messIntervall = Convert.ToInt32(inParam.getParameter("MessIntervall", 5));
                bool Status = false;
                double[] ZeitMessArray = null;
                Zahlermessung(messIntervall, ref Status, ref ZeitMessArray);
                outParam.setParameter("Status", Status);
                outParam.setParameter("ZeitMessArray", ZeitMessArray);
                return;
            }
            throw new ServiceDialogMethodUnsupportedException(method);
        }

        public virtual void Zahlermessung(int MessIntervall, ref bool Status, ref double[] ZeitMessArray)
        {
            int num = 0;
            Logger.WriteInformation("Zahlermessung called");
            double[] array = (double[])IstaModuleBase.__initArray<double>(new int[1] { 1000 }, 0.0);
            int num2 = 1000;
            int num3 = 1;
            bool flag = false;
            uint num4 = 0u;
            base._DoLoopHandling = true;
            for (int i = 0; i < 999; i++)
            {
                array[i] = 1.0;
            }
            base._DoLoopHandling = false;
            ParameterContainer parameterContainer = new ParameterContainer();
            ParameterContainer outParam = new ParameterContainer();
            ParameterContainer parameterContainer2 = new ParameterContainer();
            base.Factory.CreateServiceDialog(this, "Zahlermessung", "51695499", _globalTabModuleISTA, 3145, parameterContainer, parameterContainer2).Invoke("ReserveIMIBAdapter", parameterContainer, outParam, parameterContainer2);
            try
            {
                CtnDevice.Stop();
            }
            catch (Exception exception)
            {
                Log.WarningException("IMIB-ZAEHLER.Zaehlermessung(Stop1)", exception);
                Status = false;
                goto IL_03e5;
            }
            try
            {
                CtnDevice.Reset();
            }
            catch (Exception exception2)
            {
                Log.WarningException("IMIB-ZAEHLER.Zaehlermessung(Reset1)", exception2);
                Status = false;
                goto IL_03e5;
            }
            ConfigurationContainer configurationContainer = null;
            configurationContainer = ConfigurationContainer.Deserialize("<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<ConfigurationContainer xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" Name=\"_SpExtract\" MajorVersion=\"1\" MinorVersion=\"0\">\r\n  <Header>\r\n    <Version Major=\"0\" Minor=\"1\" />\r\n    <Adapter Name=\"BMW IMIB\">\r\n      <ClassReference FullClassName=\"IMIBAdapter.IMIB\" Location=\"IMIBAdapter, Version=1.0.7.0, Culture=neutral, PublicKeyToken=null\" />\r\n      <SubDeviceCollection />\r\n    </Adapter>\r\n  </Header>\r\n  <Body TextDictionaryConatinerFileName=\"IMIBAdapter.IMIB.Simple.TextDictionary.xml\" TextDictionaryName=\"IMIBAdapter.IMIB.Simple.Comments\">\r\n    <Configuration Name=\"BMW IMIB_SpExtract\">\r\n      <Parametrization xsi:type=\"SingleChoice\" Name=\"Device\" Title=\"Device\">\r\n        <Children>\r\n          <Node xsi:type=\"MultipleChoice\" Name=\"CNT\" CommentId=\"33\" TranslationMode=\"DesigntimeOnly\">\r\n            <Children>\r\n              <Node xsi:type=\"SingleChoice\" Name=\"Mode\">\r\n                <Children>\r\n                  <Node xsi:type=\"All\" Name=\"PulseWidth\" CommentId=\"28\" TranslationMode=\"DesigntimeOnly\">\r\n                    <Children>\r\n                      <Node xsi:type=\"Value\" Name=\"FrameEnabled\" CommentId=\"25\" TranslationMode=\"DesigntimeOnly\">\r\n                        <Literal>\r\n                          <Bool>true</Bool>\r\n                        </Literal>\r\n                      </Node>\r\n                      <Node xsi:type=\"Value\" Name=\"AverageEnabled\" CommentId=\"26\" TranslationMode=\"DesigntimeOnly\">\r\n                        <Literal>\r\n                          <Bool>true</Bool>\r\n                        </Literal>\r\n                      </Node>\r\n                      <Node xsi:type=\"Value\" Name=\"FrameLength\" CommentId=\"27\" TranslationMode=\"DesigntimeOnly\">\r\n                        <Literal>\r\n                          <UShort>900</UShort>\r\n                        </Literal>\r\n                        <Constraint xsi:type=\"RangeConstraint\">\r\n                          <Ranges>\r\n                            <Range>\r\n                              <LowerBound>\r\n                                <UShort>0</UShort>\r\n                              </LowerBound>\r\n                              <UpperBound>\r\n                                <UShort>1024</UShort>\r\n                              </UpperBound>\r\n                            </Range>\r\n                          </Ranges>\r\n                        </Constraint>\r\n                      </Node>\r\n                    </Children>\r\n                  </Node>\r\n                </Children>\r\n              </Node>\r\n              <Node xsi:type=\"All\" Name=\"SignalTrigger\" CommentId=\"30\" TranslationMode=\"DesigntimeOnly\">\r\n                <Children>\r\n                  <Node xsi:type=\"Value\" Name=\"Filter\" CommentId=\"1\" TranslationMode=\"DesigntimeOnly\">\r\n                    <Literal>\r\n                      <Text>Off</Text>\r\n                    </Literal>\r\n                    <Constraint xsi:type=\"ValueConstraint\">\r\n                      <Values>\r\n                        <Value>\r\n                          <Text>Off</Text>\r\n                        </Value>\r\n                        <Value>\r\n                          <Text>100Hz</Text>\r\n                        </Value>\r\n                        <Value>\r\n                          <Text>1kHz</Text>\r\n                        </Value>\r\n                        <Value>\r\n                          <Text>10kHz</Text>\r\n                        </Value>\r\n                        <Value>\r\n                          <Text>450kHz</Text>\r\n                        </Value>\r\n                      </Values>\r\n                    </Constraint>\r\n                  </Node>\r\n                  <Node xsi:type=\"SingleChoice\" Name=\"Source\" CommentId=\"2\" TranslationMode=\"DesigntimeOnly\">\r\n                    <Children>\r\n                      <Node xsi:type=\"All\" Name=\"Probes2\" Title=\"Tastspitze 2\" TitleId=\"9\" TranslationMode=\"DesigntimeOnly\">\r\n                        <Children>\r\n                          <Node xsi:type=\"SingleChoice\" Name=\"Function\" CommentId=\"4\" TranslationMode=\"DesigntimeOnly\" DefaultChild=\"Voltage\">\r\n                            <Children>\r\n                              <Node xsi:type=\"All\" Name=\"Voltage\" TranslationMode=\"DesigntimeOnly\">\r\n                                <Children>\r\n                                  <Node xsi:type=\"Value\" Name=\"Coupling\" CommentId=\"3\" TranslationMode=\"DesigntimeOnly\">\r\n                                    <Literal>\r\n                                      <Text>DC</Text>\r\n                                    </Literal>\r\n                                    <Constraint xsi:type=\"ValueConstraint\">\r\n                                      <Values>\r\n                                        <Value>\r\n                                          <Text>GND</Text>\r\n                                        </Value>\r\n                                        <Value>\r\n                                          <Text>AC</Text>\r\n                                        </Value>\r\n                                        <Value>\r\n                                          <Text>DC</Text>\r\n                                        </Value>\r\n                                      </Values>\r\n                                    </Constraint>\r\n                                  </Node>\r\n                                  <Node xsi:type=\"SingleChoice\" Name=\"Range\" CommentId=\"5\" TranslationMode=\"DesigntimeOnly\" DefaultChild=\"Auto\">\r\n                                    <Children>\r\n                                      <Node xsi:type=\"All\" Name=\"20V\" Title=\"\" TranslationMode=\"DesigntimeOnly\">\r\n                                        <Children />\r\n                                      </Node>\r\n                                    </Children>\r\n                                  </Node>\r\n                                </Children>\r\n                              </Node>\r\n                            </Children>\r\n                          </Node>\r\n                        </Children>\r\n                      </Node>\r\n                    </Children>\r\n                  </Node>\r\n                  <Node xsi:type=\"Value\" Name=\"Channel\" CommentId=\"6\" TranslationMode=\"DesigntimeOnly\">\r\n                    <Literal>\r\n                      <UShort>0</UShort>\r\n                    </Literal>\r\n                    <Constraint xsi:type=\"StepConstraint\">\r\n                      <StepRanges>\r\n                        <StepRange>\r\n                          <LowerBound>\r\n                            <UShort>1</UShort>\r\n                          </LowerBound>\r\n                          <UpperBound>\r\n                            <UShort>10</UShort>\r\n                          </UpperBound>\r\n                          <Step>\r\n                            <UShort>1</UShort>\r\n                          </Step>\r\n                        </StepRange>\r\n                      </StepRanges>\r\n                    </Constraint>\r\n                  </Node>\r\n                  <Node xsi:type=\"Value\" Name=\"Level\">\r\n                    <Literal>\r\n                      <Float>7.03999329</Float>\r\n                    </Literal>\r\n                    <Constraint xsi:type=\"StepConstraint\">\r\n                      <StepRanges>\r\n                        <StepRange>\r\n                          <LowerBound>\r\n                            <Float>-125</Float>\r\n                          </LowerBound>\r\n                          <UpperBound>\r\n                            <Float>125</Float>\r\n                          </UpperBound>\r\n                          <Step>\r\n                            <Float>0.01</Float>\r\n                          </Step>\r\n                        </StepRange>\r\n                      </StepRanges>\r\n                    </Constraint>\r\n                  </Node>\r\n                  <Node xsi:type=\"Value\" Name=\"Edge\">\r\n                    <Literal>\r\n                      <Text>Both</Text>\r\n                    </Literal>\r\n                    <Constraint xsi:type=\"ValueConstraint\">\r\n                      <Values>\r\n                        <Value>\r\n                          <Text>Pos</Text>\r\n                        </Value>\r\n                        <Value>\r\n                          <Text>Neg</Text>\r\n                        </Value>\r\n                      </Values>\r\n                    </Constraint>\r\n                  </Node>\r\n                </Children>\r\n              </Node>\r\n              <Node xsi:type=\"Value\" Name=\"TimeOut\">\r\n                <Literal>\r\n                  <Float>15</Float>\r\n                </Literal>\r\n                <Constraint xsi:type=\"StepConstraint\">\r\n                  <StepRanges>\r\n                    <StepRange>\r\n                      <LowerBound>\r\n                        <Float>0</Float>\r\n                      </LowerBound>\r\n                      <UpperBound>\r\n                        <Float>409.5</Float>\r\n                      </UpperBound>\r\n                      <Step>\r\n                        <Float>1E-07</Float>\r\n                      </Step>\r\n                    </StepRange>\r\n                  </StepRanges>\r\n                </Constraint>\r\n                <Unit Name=\"s\" Measure=\"Time\" />\r\n              </Node>\r\n            </Children>\r\n          </Node>\r\n        </Children>\r\n      </Parametrization>\r\n      <Run xsi:type=\"SingleChoice\" Name=\"Methods\" Title=\"Methods\">\r\n        <Children>\r\n          <Node xsi:type=\"SingleChoice\" Name=\"Device\">\r\n            <Children>\r\n              <Node xsi:type=\"SingleChoice\" Name=\"CNT\">\r\n                <Children>\r\n                  <Node xsi:type=\"Executable\" Name=\"Setup\" CommentId=\"61\" TranslationMode=\"DesigntimeOnly\" Tag=\"CNT\">\r\n                    <Children>\r\n                      <Node xsi:type=\"All\" Name=\"Argument\">\r\n                        <Children>\r\n                          <Node xsi:type=\"Value\" Name=\"CAL\">\r\n                            <Literal>\r\n                              <Text>Auto</Text>\r\n                            </Literal>\r\n                            <Constraint xsi:type=\"ValueConstraint\">\r\n                              <Values>\r\n                                <Value>\r\n                                  <Text>Auto</Text>\r\n                                </Value>\r\n                                <Value>\r\n                                  <Text>Yes</Text>\r\n                                </Value>\r\n                                <Value>\r\n                                  <Text>No</Text>\r\n                                </Value>\r\n                              </Values>\r\n                            </Constraint>\r\n                          </Node>\r\n                        </Children>\r\n                      </Node>\r\n                    </Children>\r\n                  </Node>\r\n                </Children>\r\n              </Node>\r\n            </Children>\r\n          </Node>\r\n        </Children>\r\n      </Run>\r\n    </Configuration>\r\n  </Body>\r\n</ConfigurationContainer>");
            try
            {
                ImibCounterConfigData cntField = new MeasuringConfigurationAdapter(configurationContainer).ParseParametrization().CntField;
                cntField.AverageEnabled = true;
                cntField.FrameEnabled = true;
                CtnDevice.Initialize(cntField);
                CtnDevice.Setup();
            }
            catch (Exception exception3)
            {
                Log.WarningException("IMIB_ZAEHLER.Zaehlermessung(Setup)", exception3);
                Status = false;
                goto IL_03e5;
            }
            ConfigurationContainer.Deserialize("<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<ConfigurationContainer xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" Name=\"_SpExtract\" MajorVersion=\"1\" MinorVersion=\"0\">\r\n  <Header>\r\n    <Version Major=\"0\" Minor=\"1\" />\r\n    <Adapter Name=\"BMW IMIB\">\r\n      <ClassReference FullClassName=\"IMIBAdapter.IMIB\" Location=\"IMIBAdapter, Version=1.0.7.0, Culture=neutral, PublicKeyToken=null\" />\r\n      <SubDeviceCollection />\r\n    </Adapter>\r\n  </Header>\r\n  <Body TextDictionaryConatinerFileName=\"IMIBAdapter.IMIB.Simple.TextDictionary.xml\" TextDictionaryName=\"IMIBAdapter.IMIB.Simple.Comments\">\r\n    <Configuration Name=\"BMW IMIB_SpExtract\">\r\n      <Parametrization xsi:type=\"SingleChoice\" Name=\"Device\" Title=\"Device\">\r\n        <Children>\r\n          <Node xsi:type=\"All\" Name=\"DMM1\" CommentId=\"9\" TranslationMode=\"DesigntimeOnly\">\r\n            <Children>\r\n              <Node xsi:type=\"Value\" Name=\"Filter\" CommentId=\"1\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <Text>Off</Text>\r\n                </Literal>\r\n                <Constraint xsi:type=\"ValueConstraint\">\r\n                  <Values>\r\n                    <Value>\r\n                      <Text>Off</Text>\r\n                    </Value>\r\n                    <Value>\r\n                      <Text>100Hz</Text>\r\n                    </Value>\r\n                    <Value>\r\n                      <Text>1kHz</Text>\r\n                    </Value>\r\n                    <Value>\r\n                      <Text>10kHz</Text>\r\n                    </Value>\r\n                    <Value>\r\n                      <Text>450kHz</Text>\r\n                    </Value>\r\n                  </Values>\r\n                </Constraint>\r\n              </Node>\r\n              <Node xsi:type=\"SingleChoice\" Name=\"Source\" CommentId=\"2\" TranslationMode=\"DesigntimeOnly\">\r\n                <Children>\r\n                  <Node xsi:type=\"All\" Name=\"Probes1\" Title=\"Tastspitze 1\" TitleId=\"1\" TranslationMode=\"DesigntimeOnly\">\r\n                    <Children>\r\n                      <Node xsi:type=\"SingleChoice\" Name=\"Function\" CommentId=\"4\" TranslationMode=\"DesigntimeOnly\" DefaultChild=\"Voltage\">\r\n                        <Children>\r\n                          <Node xsi:type=\"All\" Name=\"Voltage\" TranslationMode=\"DesigntimeOnly\">\r\n                            <Children>\r\n                              <Node xsi:type=\"Value\" Name=\"Coupling\" CommentId=\"3\" TranslationMode=\"DesigntimeOnly\">\r\n                                <Literal>\r\n                                  <Text>DC</Text>\r\n                                </Literal>\r\n                                <Constraint xsi:type=\"ValueConstraint\">\r\n                                  <Values>\r\n                                    <Value>\r\n                                      <Text>GND</Text>\r\n                                    </Value>\r\n                                    <Value>\r\n                                      <Text>AC</Text>\r\n                                    </Value>\r\n                                    <Value>\r\n                                      <Text>DC</Text>\r\n                                    </Value>\r\n                                  </Values>\r\n                                </Constraint>\r\n                              </Node>\r\n                              <Node xsi:type=\"SingleChoice\" Name=\"Range\" CommentId=\"5\" TranslationMode=\"DesigntimeOnly\" DefaultChild=\"Auto\">\r\n                                <Children>\r\n                                  <Node xsi:type=\"All\" Name=\"Auto\">\r\n                                    <Children />\r\n                                  </Node>\r\n                                </Children>\r\n                              </Node>\r\n                            </Children>\r\n                          </Node>\r\n                        </Children>\r\n                      </Node>\r\n                    </Children>\r\n                  </Node>\r\n                </Children>\r\n              </Node>\r\n              <Node xsi:type=\"Value\" Name=\"Mode\" CommentId=\"7\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <Text>Normal</Text>\r\n                </Literal>\r\n                <Constraint xsi:type=\"ValueConstraint\">\r\n                  <Values>\r\n                    <Value>\r\n                      <Text>Normal</Text>\r\n                    </Value>\r\n                    <Value>\r\n                      <Text>Average</Text>\r\n                    </Value>\r\n                    <Value>\r\n                      <Text>RMS_Norm</Text>\r\n                    </Value>\r\n                    <Value>\r\n                      <Text>RMS_Low</Text>\r\n                    </Value>\r\n                  </Values>\r\n                </Constraint>\r\n              </Node>\r\n            </Children>\r\n          </Node>\r\n        </Children>\r\n      </Parametrization>\r\n      <Run xsi:type=\"SingleChoice\" Name=\"Methods\" Title=\"Methods\">\r\n        <Children>\r\n          <Node xsi:type=\"SingleChoice\" Name=\"Device\">\r\n            <Children>\r\n              <Node xsi:type=\"SingleChoice\" Name=\"CNT\">\r\n                <Children>\r\n                  <Node xsi:type=\"Executable\" Name=\"Start\" CommentId=\"62\" TranslationMode=\"DesigntimeOnly\" Tag=\"CNT\">\r\n                    <Children>\r\n                      <Node xsi:type=\"All\" Name=\"Argument\">\r\n                        <Children>\r\n                          <Node xsi:type=\"Value\" Name=\"VALID\">\r\n                            <Literal>\r\n                              <Bool>false</Bool>\r\n                            </Literal>\r\n                          </Node>\r\n                          <Node xsi:type=\"Value\" Name=\"TIMESTAMP\">\r\n                            <Literal>\r\n                              <Bool>false</Bool>\r\n                            </Literal>\r\n                          </Node>\r\n                        </Children>\r\n                      </Node>\r\n                    </Children>\r\n                  </Node>\r\n                </Children>\r\n              </Node>\r\n            </Children>\r\n          </Node>\r\n        </Children>\r\n      </Run>\r\n    </Configuration>\r\n  </Body>\r\n</ConfigurationContainer>");
            try
            {
                CtnDevice.Start();
            }
            catch (Exception exception4)
            {
                Log.WarningException("IMIB_ZAHELER.Zaehlermessung(Start)", exception4);
                Status = false;
                goto IL_03e5;
            }
            ConfigurationContainer.Deserialize("<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<ConfigurationContainer xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" Name=\"_SpExtract\" MajorVersion=\"1\" MinorVersion=\"0\">\r\n  <Header>\r\n    <Version Major=\"0\" Minor=\"1\" />\r\n    <Adapter Name=\"BMW IMIB\">\r\n      <ClassReference FullClassName=\"IMIBAdapter.IMIB\" Location=\"IMIBAdapter, Version=1.0.7.0, Culture=neutral, PublicKeyToken=null\" />\r\n      <SubDeviceCollection />\r\n    </Adapter>\r\n  </Header>\r\n  <Body TextDictionaryConatinerFileName=\"IMIBAdapter.IMIB.Simple.TextDictionary.xml\" TextDictionaryName=\"IMIBAdapter.IMIB.Simple.Comments\">\r\n    <Configuration Name=\"BMW IMIB_SpExtract\">\r\n      <Parametrization xsi:type=\"SingleChoice\" Name=\"Device\" Title=\"Device\">\r\n        <Children>\r\n          <Node xsi:type=\"All\" Name=\"DMM1\" CommentId=\"9\" TranslationMode=\"DesigntimeOnly\">\r\n            <Children>\r\n              <Node xsi:type=\"Value\" Name=\"Filter\" CommentId=\"1\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <Text>Off</Text>\r\n                </Literal>\r\n                <Constraint xsi:type=\"ValueConstraint\">\r\n                  <Values>\r\n                    <Value>\r\n                      <Text>Off</Text>\r\n                    </Value>\r\n                    <Value>\r\n                      <Text>100Hz</Text>\r\n                    </Value>\r\n                    <Value>\r\n                      <Text>1kHz</Text>\r\n                    </Value>\r\n                    <Value>\r\n                      <Text>10kHz</Text>\r\n                    </Value>\r\n                    <Value>\r\n                      <Text>450kHz</Text>\r\n                    </Value>\r\n                  </Values>\r\n                </Constraint>\r\n              </Node>\r\n              <Node xsi:type=\"SingleChoice\" Name=\"Source\" CommentId=\"2\" TranslationMode=\"DesigntimeOnly\">\r\n                <Children>\r\n                  <Node xsi:type=\"All\" Name=\"Probes1\" Title=\"Tastspitze 1\" TitleId=\"1\" TranslationMode=\"DesigntimeOnly\">\r\n                    <Children>\r\n                      <Node xsi:type=\"SingleChoice\" Name=\"Function\" CommentId=\"4\" TranslationMode=\"DesigntimeOnly\" DefaultChild=\"Voltage\">\r\n                        <Children>\r\n                          <Node xsi:type=\"All\" Name=\"Voltage\" TranslationMode=\"DesigntimeOnly\">\r\n                            <Children>\r\n                              <Node xsi:type=\"Value\" Name=\"Coupling\" CommentId=\"3\" TranslationMode=\"DesigntimeOnly\">\r\n                                <Literal>\r\n                                  <Text>DC</Text>\r\n                                </Literal>\r\n                                <Constraint xsi:type=\"ValueConstraint\">\r\n                                  <Values>\r\n                                    <Value>\r\n                                      <Text>GND</Text>\r\n                                    </Value>\r\n                                    <Value>\r\n                                      <Text>AC</Text>\r\n                                    </Value>\r\n                                    <Value>\r\n                                      <Text>DC</Text>\r\n                                    </Value>\r\n                                  </Values>\r\n                                </Constraint>\r\n                              </Node>\r\n                              <Node xsi:type=\"SingleChoice\" Name=\"Range\" CommentId=\"5\" TranslationMode=\"DesigntimeOnly\" DefaultChild=\"Auto\">\r\n                                <Children>\r\n                                  <Node xsi:type=\"All\" Name=\"Auto\">\r\n                                    <Children />\r\n                                  </Node>\r\n                                </Children>\r\n                              </Node>\r\n                            </Children>\r\n                          </Node>\r\n                        </Children>\r\n                      </Node>\r\n                    </Children>\r\n                  </Node>\r\n                </Children>\r\n              </Node>\r\n              <Node xsi:type=\"Value\" Name=\"Mode\" CommentId=\"7\" TranslationMode=\"DesigntimeOnly\">\r\n                <Literal>\r\n                  <Text>Normal</Text>\r\n                </Literal>\r\n                <Constraint xsi:type=\"ValueConstraint\">\r\n                  <Values>\r\n                    <Value>\r\n                      <Text>Normal</Text>\r\n                    </Value>\r\n                    <Value>\r\n                      <Text>Average</Text>\r\n                    </Value>\r\n                    <Value>\r\n                      <Text>RMS_Norm</Text>\r\n                    </Value>\r\n                    <Value>\r\n                      <Text>RMS_Low</Text>\r\n                    </Value>\r\n                  </Values>\r\n                </Constraint>\r\n              </Node>\r\n            </Children>\r\n          </Node>\r\n        </Children>\r\n      </Parametrization>\r\n      <Run xsi:type=\"SingleChoice\" Name=\"Methods\" Title=\"Methods\">\r\n        <Children>\r\n          <Node xsi:type=\"SingleChoice\" Name=\"Device\">\r\n            <Children>\r\n              <Node xsi:type=\"SingleChoice\" Name=\"CNT\">\r\n                <Children>\r\n                  <Node xsi:type=\"Executable\" Name=\"Read\" CommentId=\"66\" TranslationMode=\"DesigntimeOnly\" Tag=\"CNT\">\r\n                    <Children>\r\n                      <Node xsi:type=\"All\" Name=\"Argument\">\r\n                        <Children>\r\n                          <Node xsi:type=\"Value\" Name=\"ASYN\">\r\n                            <Literal>\r\n                              <Bool>false</Bool>\r\n                            </Literal>\r\n                          </Node>\r\n                          <Node xsi:type=\"Value\" Name=\"LESEN\">\r\n                            <Literal>\r\n                              <Bool>false</Bool>\r\n                            </Literal>\r\n                          </Node>\r\n                          <Node xsi:type=\"Value\" Name=\"FrameNumber\">\r\n                            <Literal>\r\n                              <UByte>0</UByte>\r\n                            </Literal>\r\n                            <Constraint xsi:type=\"RangeConstraint\">\r\n                              <Ranges>\r\n                                <Range>\r\n                                  <LowerBound>\r\n                                    <UByte>0</UByte>\r\n                                  </LowerBound>\r\n                                  <UpperBound>\r\n                                    <UByte>255</UByte>\r\n                                  </UpperBound>\r\n                                </Range>\r\n                              </Ranges>\r\n                            </Constraint>\r\n                          </Node>\r\n                          <Node xsi:type=\"Value\" Name=\"SENSOR\">\r\n                            <Literal>\r\n                              <Bool>false</Bool>\r\n                            </Literal>\r\n                          </Node>\r\n                        </Children>\r\n                      </Node>\r\n                    </Children>\r\n                  </Node>\r\n                </Children>\r\n              </Node>\r\n            </Children>\r\n          </Node>\r\n        </Children>\r\n      </Run>\r\n    </Configuration>\r\n  </Body>\r\n</ConfigurationContainer>");
            int num5 = 0;
            int num6 = num5 + num2;
            try
            {
                IDictionary<string, object> dictionary = CtnDevice.Read();
                Convert.ToDouble(dictionary["/Result/Frequency"]);
                Convert.ToDouble(dictionary["/Result/Period"]);
                num4 = (uint)dictionary["/Result/ValueCount"];
                _ = (uint)dictionary["/Result/PositiveEdgeCount"];
                _ = (uint)dictionary["/Result/NegativeEdgeCount"];
                flag = (bool)dictionary["/Result/BUSY"];
            }
            catch (Exception exception5)
            {
                Log.WarningException("IMIB_ZAEHLER.Zaehlermessung(READ1)", exception5);
                Status = false;
                goto IL_03e5;
            }
            while (true)
            {
                if (num5 < num6)
                {
                    double[] array2 = new double[100];
                    base._DoLoopHandling = true;
                    num5 += 1000;
                    Sleep(MessIntervall);
                    try
                    {
                        IDictionary<string, object> dictionary2 = CtnDevice.Read();
                        Convert.ToDouble(dictionary2["/Result/Frequency"]);
                        Convert.ToDouble(dictionary2["/Result/Period"]);
                        num4 = (uint)dictionary2["/Result/ValueCount"];
                        _ = (uint)dictionary2["/Result/PositiveEdgeCount"];
                        _ = (uint)dictionary2["/Result/NegativeEdgeCount"];
                        flag = (bool)dictionary2["/Result/BUSY"];
                        array2 = new double[num4];
                        float[] array3 = (float[])dictionary2["/Result/Values"];
                        for (int j = 0; j < num4; j++)
                        {
                            array2[j] = Convert.ToDouble(array3[j]);
                        }
                    }
                    catch (Exception exception6)
                    {
                        Log.WarningException("IMIB_ZAEHLER.Zaehlermessung(READ2)", exception6);
                        Status = false;
                        break;
                    }
                    if (!flag && num4 != 0)
                    {
                        num3 = (int)(num4 / 2);
                        array[0] = num3;
                        array[1] = array2[0] + array2[1];
                        int num7 = 2;
                        base._DoLoopHandling = true;
                        for (int k = 1; k < num4 / 2; k++)
                        {
                            array[k + 1] = array[k] + (array2[num7] + array2[num7 + 1]);
                            num7 += 2;
                        }
                        base._DoLoopHandling = false;
                    }
                    base._DoLoopHandling = false;
                    continue;
                }
                try
                {
                    CtnDevice.Stop();
                }
                catch (Exception exception7)
                {
                    Log.WarningException("IMIB_ZAEHLER.Zaehlermessung(Stop2)", exception7);
                }
                try
                {
                    CtnDevice.Reset();
                }
                catch (Exception exception8)
                {
                    Log.WarningException("IMIB_ZAEHLER.Zaehlermessung(Reset2)", exception8);
                }
                base._DoLoopHandling = true;
                ZeitMessArray = array;
                base._DoLoopHandling = false;
                break;
            }
            goto IL_03e5;
            IL_03e5:
            Logger.WriteInformation("_ExitIndex is: {0}", num);
        }
    }
}
