public class GameEventParam
{
    //GAME EVENT PARAM
    //SERT A PASSER DES PARAMS PENDANT LES EVENTS ENTRE LES SCRIPTS

    public string StringValue;

    public GameEventParam(string value)
    {
        StringValue = value;
    }

    public float FloatValue;

    public GameEventParam(float value)
    {
        FloatValue = value;
    }

    public readonly bool BoolValue;

    public GameEventParam(bool value)
    {
        BoolValue = value;
    }
}