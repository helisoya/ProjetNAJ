using ANF.GUI;
using ANF.Scene;
using ANF.Utils;
using Leguar.TotalJSON;


namespace ANF.ANSL
{
    /// <summary>
    /// The Interaction Function can be used to start an interaction sequence
    /// </summary>
    [ANSLFunctionAttribute(

        functionBody: "setCameraManualRotateLerpValue",
        functionAutoComplete: new string[] {
            "setCameraManualRotateLerpValue(Angle)",
        },
        functionDesc: "Sets the current manual rotation's lerp value for the camera")]
    public class SetCameraManualRotateLerpValueFunction : ANSLFunction
    {
        public override FunctionParameterType[][] GetParametersTemplates()
        {
            return new FunctionParameterType[][] {
                new FunctionParameterType[]{ FunctionParameterType.FLOAT},
            };
        }

        protected override void OnStartProcess()
        {
            if (manager.GetWorld().GetComponent(out MainCameraController controller) &&
                parameters.GetParameter(0, out float angle))
            {
                controller.SetRotationLerpValue(angle);
            }
            EndProcess();
        }

        protected override void OnUpdate()
        {

        }

        protected override void OnCleanup()
        {

        }

        protected override void OnSave(JSON json)
        {

        }

        protected override void OnLoad(JSON json)
        {

        }
    }
}

