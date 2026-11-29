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

        functionBody: "interaction",
        functionAutoComplete: new string[] {
            "interaction(AllowManualRotation)"
        },
        functionDesc: "Starts the interaction mode")]
    public class InteractionFunction : ANSLFunction
    {
        private InteractionMode interactionMode;
        private bool waitingForInteraction;
        private bool allowManualRotation;

        public override FunctionParameterType[][] GetParametersTemplates()
        {
            return new FunctionParameterType[][] {
                new FunctionParameterType[]{FunctionParameterType.BOOL},
            };
        }

        protected override void OnStartProcess()
        {
            if (manager.GetWorld().GetComponent<InteractionMode>(out interactionMode))
            {
                if (manager.GetGUIManager().GetComponent<DialogUI>(out DialogUI dialogUI))
                    dialogUI.SetEnabled(false);

                if (parameters.GetParameter(0, out allowManualRotation) &&
                    manager.GetWorld().GetComponent(out MainCameraController cameraController))
                {
                    cameraController.SetCanManualRotate(allowManualRotation);

                    if (manager.GetGUIManager().GetComponent(out CameraManualPanUI panUI))
                        panUI.SetEnabled(allowManualRotation);
                }

                interactionMode.StartInteractionMode(allowManualRotation);

                waitingForInteraction = true;
            }

            if (!waitingForInteraction)
                EndProcess();
        }

        protected override void OnUpdate()
        {
            if (interactionMode == null)
                manager.GetWorld().GetComponent<InteractionMode>(out interactionMode);

            if (interactionMode != null && waitingForInteraction &&
                !interactionMode.inInteractionMode)
            {
                waitingForInteraction = false;

                EndProcess();

                if (allowManualRotation)
                {
                    if (manager.GetWorld().GetComponent(out MainCameraController cameraController))
                        cameraController.SetCanManualRotate(false);

                    if (manager.GetGUIManager().GetComponent(out CameraManualPanUI panUI))
                        panUI.SetEnabled(false);
                }

                string selectedScript = interactionMode.selectedScript;
                string resolvedScript = ANSLUtils.ResolveFilePath(context.GetCurrentFilepath(), selectedScript);

                if (resolvedScript != null)
                    context.LoadScript(resolvedScript);
                interactionMode = null;
            }
        }

        protected override void OnCleanup()
        {

        }

        protected override void OnSave(JSON json)
        {
            if (waitingForInteraction)
            {
                json.Add("allowManualRotation", allowManualRotation);
                json.Add("waitingForInteraction", waitingForInteraction);
            }

        }

        protected override void OnLoad(JSON json)
        {
            if (json.ContainsKey("waitingForInteraction"))
                waitingForInteraction = json.GetBool("waitingForInteraction");
            if (json.ContainsKey("allowManualRotation"))
                allowManualRotation = json.GetBool("allowManualRotation");
        }
    }
}

