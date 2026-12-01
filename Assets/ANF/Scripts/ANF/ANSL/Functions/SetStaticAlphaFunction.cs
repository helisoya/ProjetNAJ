using ANF.Scene;
using ANF.Utils;
using Leguar.TotalJSON;


namespace ANF.ANSL
{
    /// <summary>
    /// The Set Static Alpha Function can be used to fade a static object
    /// </summary>
    [ANSLFunctionAttribute(

        functionBody: "setStaticAlpha",
        functionAutoComplete: new string[] {
            "setStaticAlpha(Name;Alpha)",
            "setStaticAlpha(Name;Alpha;Duration;WaitForEnd)",
            "setStaticAlpha(Name;Alpha;Duration;WaitForEnd;Easing)"
        },
        functionDesc: "Fades a static object")]
    public class SetStaticAlphaFunction : ANSLFunction
    {
        private bool waitingForObject = false;
        private string currentObjectName;
        private StaticObject currentObject;

        public override FunctionParameterType[][] GetParametersTemplates()
        {
            return new FunctionParameterType[][] {
                new FunctionParameterType[]{FunctionParameterType.STRING, FunctionParameterType.FLOAT },
                new FunctionParameterType[]{FunctionParameterType.STRING, FunctionParameterType.FLOAT,
                    FunctionParameterType.FLOAT, FunctionParameterType.BOOL},
                new FunctionParameterType[]{FunctionParameterType.STRING, FunctionParameterType.FLOAT,
                    FunctionParameterType.FLOAT, FunctionParameterType.BOOL, FunctionParameterType.STRING},
            };
        }

        protected override void OnStartProcess()
        {
            bool endProcess = true;
            if (parameters.GetParameter(0, out currentObjectName) &&
                parameters.GetParameter(1, out float alpha) &&
                manager.GetWorld().GetComponent<StaticObjectManager>(out StaticObjectManager staticObjectManager))
            {
                if (staticObjectManager.GetSceneObject(currentObjectName, out currentObject))
                {
                    float duration = 1.0f;
                    bool waitForEnd = false;
                    bool immediate = parameters.GetTemplateId() == 0;
                    ANFLerpEase easing = ANFLerpEase.None;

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

                    currentObject.SetAlpha(alpha, immediate, duration, easing);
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
                if (!currentObject.Fading)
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

