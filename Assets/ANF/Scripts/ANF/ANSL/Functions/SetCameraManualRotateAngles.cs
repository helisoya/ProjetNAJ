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

        functionBody: "setCameraManualRotateAngles",
        functionAutoComplete: new string[] {
            "setCameraManualRotateAngles(MinAngle;MaxAngle)",
        },
        functionDesc: "Sets the current manual rotation angles for the camera")]
    public class SetCameraManualRotateAnglesFunction : ANSLFunction
    {
        public override FunctionParameterType[][] GetParametersTemplates()
        {
            return new FunctionParameterType[][] {
                new FunctionParameterType[]{ FunctionParameterType.FLOAT, FunctionParameterType.FLOAT},
            };
        }

        protected override void OnStartProcess()
        {
            if (manager.GetWorld().GetComponent(out MainCameraController controller) &&
                parameters.GetParameter(0, out float minAngle) &&
                parameters.GetParameter(1, out float maxAngle))
            {
                controller.SetAllowedCameraRotation(minAngle, maxAngle);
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

