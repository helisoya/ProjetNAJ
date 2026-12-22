using ANF.Scene;
using ANF.Utils;
using Leguar.TotalJSON;
using UnityEngine;


namespace ANF.ANSL
{
    /// <summary>
    /// The Set Static rotation Function can be used to rotate a static object
    /// </summary>
    [ANSLFunctionAttribute(

        functionBody: "setStaticRotation",
        functionAutoComplete: new string[] {
            "setStaticRotation(Name;X;Y;Z)",
            "setStaticRotation(Name;X;Y;Z;Duration;WaitForEnd)",
            "setStaticRotation(Name;X;Y;Z;Duration;WaitForEnd;Easing)",
            "setStaticRotation(Name;Marker)",
            "setStaticRotation(Name;Marker;Duration;WaitForEnd)",
            "setStaticRotation(Name;Marker;Duration;WaitForEnd;Easing)"
        },
        functionDesc: "Rotates a static object")]
    public class SetStaticRotationFunction : ANSLFunction
    {
        private bool waitingForObject = false;
        private string currentObjectName;
        private StaticObject currentObject;

        public override FunctionParameterType[][] GetParametersTemplates()
        {
            return new FunctionParameterType[][] {
                new FunctionParameterType[]{FunctionParameterType.STRING,
                    FunctionParameterType.FLOAT, FunctionParameterType.FLOAT, FunctionParameterType.FLOAT },
                new FunctionParameterType[]{FunctionParameterType.STRING,
                    FunctionParameterType.FLOAT, FunctionParameterType.FLOAT, FunctionParameterType.FLOAT,
                    FunctionParameterType.FLOAT, FunctionParameterType.BOOL },
                new FunctionParameterType[]{FunctionParameterType.STRING,
                    FunctionParameterType.FLOAT, FunctionParameterType.FLOAT, FunctionParameterType.FLOAT,
                    FunctionParameterType.FLOAT, FunctionParameterType.BOOL,FunctionParameterType.STRING },
                new FunctionParameterType[]{FunctionParameterType.STRING, FunctionParameterType.STRING },
                new FunctionParameterType[]{FunctionParameterType.STRING, FunctionParameterType.STRING,
                    FunctionParameterType.FLOAT, FunctionParameterType.BOOL},
                new FunctionParameterType[]{FunctionParameterType.STRING, FunctionParameterType.STRING,
                    FunctionParameterType.FLOAT, FunctionParameterType.BOOL, FunctionParameterType.STRING},
            };
        }

        protected override void OnStartProcess()
        {
            bool endProcess = true;
            if (parameters.GetParameter(0, out currentObjectName) &&
                manager.GetWorld().GetComponent<StaticObjectManager>(out StaticObjectManager staticObjectManager))
            {
                if (staticObjectManager.GetSceneObject(currentObjectName, out currentObject))
                {
                    Vector3 position = Vector3.zero;
                    float duration = 1.0f;
                    bool waitForEnd = false;
                    bool immediate = parameters.GetTemplateId() == 0 || parameters.GetTemplateId() == 3;
                    ANFLerpEase easing = ANFLerpEase.None;

                    if (parameters.GetTemplateId() <= 2)
                    {
                        // Explicit
                        if (parameters.GetParameter(1, out float x) &&
                            parameters.GetParameter(2, out float y) &&
                            parameters.GetParameter(3, out float z))
                        {
                            position = new Vector3(x, y, z);
                        }

                        if (!immediate)
                        {
                            if (!parameters.GetParameter(5, out waitForEnd))
                                waitForEnd = false;

                            if (!parameters.GetParameter(4, out duration))
                                duration = 1.0f;

                            if (parameters.GetParameter(6, out string easingStr))
                                easing = ANFUtils.ParseEasing(easingStr);
                            else
                                easing = ANFLerpEase.None;
                        }
                    }
                    else if (parameters.GetParameter(1, out string marker))
                    {
                        bool isCameraMarker = marker.StartsWith("C/");

                        if (!immediate)
                        {
                            if (!parameters.GetParameter(3, out waitForEnd))
                                waitForEnd = false;

                            if (!parameters.GetParameter(2, out duration))
                                duration = 1.0f;

                            if (parameters.GetParameter(4, out string easingStr))
                                easing = ANFUtils.ParseEasing(easingStr);
                            else
                                easing = ANFLerpEase.None;
                        }

                        if (!isCameraMarker &&
                            manager.GetWorld().GetComponent<ANF.Scene.BackgroundManager>(out ANF.Scene.BackgroundManager backgroundManager))
                        {
                            ANF.Scene.Background currentBackground = backgroundManager.GetBackground();

                            if (currentBackground != null)
                                position = currentBackground.GetMarkerRotation(marker);

                        }
                        else if (isCameraMarker &&
                            manager.GetWorld().GetComponent(out MainCameraController mainCameraController))
                        {
                            marker = marker.Substring(2);
                            position = mainCameraController.GetCameraMarkerRotation(marker);
                        }
                    }

                    currentObject.SetRotation(position, immediate, duration, easing);
                    waitingForObject = !immediate && waitForEnd;
                    endProcess = !waitingForObject;
                }
            }

            if (endProcess)
                EndProcess();
        }

        protected override void OnUpdate()
        {
            if (currentObject == null)
            {
                if (!manager.GetWorld().GetComponent<StaticObjectManager>(out StaticObjectManager staticObjectManager))
                    return;
                if (!staticObjectManager.GetSceneObject(currentObjectName, out currentObject))
                    return;
            }

            if (currentObject != null && waitingForObject)
            {
                if (!currentObject.Rotating)
                {
                    waitingForObject = false;
                    currentObjectName = null;
                    currentObject = null;
                    EndProcess();
                }
            }
        }

        protected override void OnCleanup()
        {
            currentObject = null;
        }

        protected override void OnSave(JSON json)
        {
            json.Add("waitingForObject", waitingForObject);
            json.Add("currentObjectName", currentObjectName);
        }

        protected override void OnLoad(JSON json)
        {
            if (json.ContainsKey("waitingForObject"))
                waitingForObject = json.GetBool("waitingForObject");

            if (json.ContainsKey("currentObjectName"))
                currentObjectName = json.GetString("currentObjectName");
        }
    }
}

