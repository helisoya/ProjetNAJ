using ANF.Scene;
using ANF.Utils;
using Leguar.TotalJSON;
using UnityEngine;


namespace ANF.ANSL
{
    /// <summary>
    /// The Set Camera Position Function can be used to move the camera
    /// </summary>
    [ANSLFunctionAttribute(

        functionBody: "setCameraRotation",
        functionAutoComplete: new string[] {
            "setCameraRotation(X;Y;Z)",
            "setCameraRotation(X;Y;Z;Duration;WaitForEnd)",
            "setCameraRotation(X;Y;Z;Duration;WaitForEnd;Easing)",
            "setCameraRotation(Marker)",
            "setCameraRotation(Marker;Duration;WaitForEnd)",
            "setCameraRotation(Marker;Duration;WaitForEnd;Easing)",
            "setCameraRotation(default)",
            "setCameraRotation(default;Duration;WaitForEnd)",
            "setCameraRotation(default;Duration;WaitForEnd;Easing)",
            "setCameraRotation(manualRotate)",
            "setCameraRotation(manualRotate;Duration;WaitForEnd)",
            "setCameraRotation(manualRotate;Duration;WaitForEnd;Easing)"
        },
        functionDesc: "Rotates the camera")]
    public class SetCameraRotationFunction : ANSLFunction
    {
        private bool waitingForObject = false;
        private MainCameraController cameraController;

        public override FunctionParameterType[][] GetParametersTemplates()
        {
            return new FunctionParameterType[][] {
                new FunctionParameterType[]{ FunctionParameterType.FLOAT, FunctionParameterType.FLOAT, FunctionParameterType.FLOAT },
                new FunctionParameterType[]{ FunctionParameterType.FLOAT, FunctionParameterType.FLOAT, FunctionParameterType.FLOAT,
                    FunctionParameterType.FLOAT, FunctionParameterType.BOOL },
                new FunctionParameterType[]{ FunctionParameterType.FLOAT, FunctionParameterType.FLOAT, FunctionParameterType.FLOAT,
                    FunctionParameterType.FLOAT, FunctionParameterType.BOOL, FunctionParameterType.STRING },
                new FunctionParameterType[]{FunctionParameterType.STRING },
                new FunctionParameterType[]{FunctionParameterType.STRING, FunctionParameterType.FLOAT, FunctionParameterType.BOOL},
                new FunctionParameterType[]{FunctionParameterType.STRING, FunctionParameterType.FLOAT, FunctionParameterType.BOOL, FunctionParameterType.STRING},
            };
        }

        protected override void OnStartProcess()
        {
            bool endProcess = true;
            if (manager.GetWorld().GetComponent<MainCameraController>(out cameraController))
            {
                Vector3 rotation = Vector3.zero;
                float duration = 1.0f;
                bool waitForEnd = false;
                bool immediate = parameters.GetTemplateId() == 0 || parameters.GetTemplateId() == 3;
                ANFLerpEase easing = ANFLerpEase.None;

                if (parameters.GetTemplateId() <= 2)
                {
                    // Explicit
                    if (parameters.GetParameter(0, out float x) &&
                        parameters.GetParameter(1, out float y) &&
                        parameters.GetParameter(2, out float z))
                    {
                        rotation = new Vector3(x, y, z);
                    }

                    if (!immediate)
                    {
                        if (!parameters.GetParameter(4, out waitForEnd))
                            waitForEnd = false;

                        if (!parameters.GetParameter(3, out duration))
                            duration = 1.0f;

                        if (parameters.GetParameter(5, out string easingStr))
                            easing = ANFUtils.ParseEasing(easingStr);
                        else
                            easing = ANFLerpEase.None;
                    }
                }
                else
                {
                    // Marker
                    if (parameters.GetParameter(0, out string marker))
                    {
                        if (marker.Equals("default"))
                        {
                            rotation = cameraController.GetDefaultRotation();
                        }
                        else if (marker.Equals("manualRotate"))
                        {
                            rotation = cameraController.ComputeCameraManualRotationEuler();
                        }
                        else if (manager.GetWorld().GetComponent<BackgroundManager>(out BackgroundManager backgroundManager))
                        {
                            Background currentBackground = backgroundManager.GetBackground();

                            if (currentBackground != null && marker != null)
                            {
                                rotation = currentBackground.GetMarkerRotation(marker);
                            }
                        }

                        if (!immediate)
                        {
                            if (!parameters.GetParameter(2, out waitForEnd))
                                waitForEnd = false;

                            if (!parameters.GetParameter(1, out duration))
                                duration = 1.0f;

                            if (parameters.GetParameter(3, out string easingStr))
                                easing = ANFUtils.ParseEasing(easingStr);
                            else
                                easing = ANFLerpEase.None;
                        }
                    }
                }

                cameraController.SetRotation(rotation, immediate, duration, easing);
                waitingForObject = !immediate && waitForEnd;
                endProcess = !waitingForObject;

            }

            if (endProcess)
                EndProcess();
        }

        protected override void OnUpdate()
        {
            if (cameraController == null)
            {
                if (!manager.GetWorld().GetComponent<MainCameraController>(out cameraController))
                    return;
            }

            if (cameraController != null && waitingForObject)
            {
                if (!cameraController.Rotating)
                {
                    waitingForObject = false;
                    cameraController = null;
                    EndProcess();
                }
            }
        }

        protected override void OnCleanup()
        {
            cameraController = null;
        }

        protected override void OnSave(JSON json)
        {
            json.Add("waitingForObject", waitingForObject);
        }

        protected override void OnLoad(JSON json)
        {
            if (json.ContainsKey("waitingForObject"))
                waitingForObject = json.GetBool("waitingForObject");
        }
    }
}

