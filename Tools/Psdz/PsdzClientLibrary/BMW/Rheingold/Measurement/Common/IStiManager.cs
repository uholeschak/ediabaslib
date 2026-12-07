namespace BMW.Rheingold.Measurement.Common;

public interface IStiManager
{
    StiModel Model { get; }

    void ActivateFunction(EnumStimulatorFunction stimulatorFunction);

    void SetCoCurrent(int data);

    void SetGeneratorAmplitude(float data);

    void SetGeneratorFrequency(float data);

    void SetGeneratorOffset(float data);

    void SetGeneratorWaveForm(EnumStiWaveform data);

    void SetResistance(int data);

    void SetGeneratorDutyCycle(int data);

    void Start();

    void Stop();
}
