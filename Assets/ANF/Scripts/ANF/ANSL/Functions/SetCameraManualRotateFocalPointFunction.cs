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

        functionBody: "setCameraManualRotateFocalPoint",
        functionAutoComplete: new string[] {
            "setCameraManualRotateFocalPoint(X;Y;Z;ResetPosition)",
            "setCameraManualRotateFocalPoint(Marker;ResetPosition)",
            "setCameraManualRotateFocalPoint(current;ResetPosition)"
        },
        functionDesc: "Sets the manual rotation focal point for the camera")]
    public class SetCameraManualRotateFocalPointFunction : ANSLFunction
    {
        public override FunctionParameterType[][] GetParametersTemplates()
        {
            return new FunctionParameterType[][] {
                new FunctionParameterType[]{ FunctionParameterType.FLOAT, FunctionParameterType.FLOAT,
                    FunctionParameterType.FLOAT, FunctionParameterType.BOOL},
                new FunctionParameterType[]{ FunctionParameterType.STRING, FunctionParameterType.BOOL},
            };
        }

        protected override void OnStartProcess()
        {
            if (manager.GetWorld().GetComponent(out MainCameraController controller))
            {
                if (parameters.GetTemplateId() == 0 &&
                    parameters.GetParameter(0, out float x) &&
                    parameters.GetParameter(1, out float y) &&
                    parameters.GetParameter(2, out float z) &&
                    parameters.GetParameter(3, out bool resetPosition))
                {
                    controller.SetManualRotationFocalPoint(new UnityEngine.Vector3(x, y, z), resetPosition);
                }
                else if (parameters.GetTemplateId() == 1 &&
                    parameters.GetParameter(0, out string markerId) &&
                    parameters.GetParameter(1, out bool resetPosition2))
                {
                    if (markerId.Equals("current"))
                    {
                        controller.SetManualRotationFocalPointToCurrentRotation(resetPosition2);
                    }
                    else if (manager.GetWorld().GetComponent(out BackgroundManager backgroundManager))
                    {
                        Background background = backgroundManager.GetBackground();
                        if (background)
                            controller.SetManualRotationFocalPoint(background.GetMarkerRotation(markerId), resetPosition2);
                    }
                }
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

