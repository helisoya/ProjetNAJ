using Leguar.TotalJSON;
using Unity.VisualScripting;
using UnityEngine;

namespace ANF.Utils
{
    /// <summary>
	/// The ANF Lerp Easing
	/// </summary>
    public enum ANFLerpEase
    {
        None,
        InSine,
        OutSine,
        InOutSine,
        InQuad,
        OutQuad,
        InOutQuad,
        InCubic,
        OutCubic,
        InOutCubic,
        InQuart,
        OutQuart,
        InOutQuart,
        InQuint,
        OutQuint,
        InOutQuint,
        InExpo,
        OutExpo,
        InOutExpo,
        InCirc,
        OutCirc,
        InOutCirc,
        InBack,
        OutBack,
        InOutBack,
        InElastic,
        OutElastic,
        InOutElastic,
        InBounce,
        OutBounce,
        InOutBounce,
    }

    /// <summary>
	/// Represents an instance of a lerp
	/// </summary>
    public abstract class LerpInstance<Type>
    {
        public Type start { get; protected set; }
        public float t { get; protected set; }
        public Type target { get; protected set; }
        public float transitionDuration { get; protected set; }
        public ANFLerpEase easing { get; protected set; }
        protected Type currentValue;

        public bool lerping { get; protected set; }

        /// <summary>
		/// Starts a new lerp
		/// </summary>
		/// <param name="startValue">The start value</param>
		/// <param name="targetValue">The target value</param>
		/// <param name="duration">The transition duration</param>
        /// <param name="easing">The easing to use</param>
        public void StartLerp(Type startValue, Type targetValue, float duration, ANFLerpEase easing = ANFLerpEase.None)
        {
            lerping = true;
            t = 0;
            start = startValue;
            target = targetValue;
            transitionDuration = duration;
            this.easing = easing;
            currentValue = startValue;
        }

        /// <summary>
		/// Changes the easing in use for this 
		/// </summary>
		/// <param name="easing">The new easing to use</param>
        public void ChangeEasing(ANFLerpEase easing)
        {
            this.easing = easing;
        }

        /// <summary>
		/// Changes the duration of the lerp (not recommanded)
		/// </summary>
		/// <param name="duration">The new duration</param>
        public void ChangeDuration(float duration)
        {
            transitionDuration = duration;
        }

        /// <summary>
        /// Stops the lerp
        /// </summary>
        public void StopLerp()
        {
            lerping = false;
        }

        /// <summary>
        /// Gets the current value
        /// </summary>
        /// <returns>The current value</returns>
        public Type Get()
        {
            return currentValue;
        }

        /// <summary>
        /// Updates the lerp
        /// </summary>
        /// <returns>The updated value</returns>
        public abstract Type Update();

        public void Save(JSON json)
        {
            json.Add("lerping", lerping);

            json.Add("start", start);
            json.Add("t", t);
            json.Add("target", target);
            json.Add("transitionDuration", transitionDuration);
            json.Add("easing", (int)easing);
            json.Add("currentValue", currentValue);
        }

        public abstract void Load(JSON json);
    }

    /// <summary>
	/// Represents a lerp instance for a float
	/// </summary>
    public class LerpInstanceFloat : LerpInstance<float>
    {
        public override void Load(JSON json)
        {
            if (json.ContainsKey("easing"))
                easing = (ANFLerpEase)json.GetInt("easing");
            if (json.ContainsKey("currentValue"))
                currentValue = json.GetFloat("currentValue");
            if (json.ContainsKey("lerping"))
                lerping = json.GetBool("lerping");
            if (json.ContainsKey("target"))
                target = json.GetFloat("target");
            if (json.ContainsKey("start"))
                start = json.GetFloat("start");
            if (json.ContainsKey("t"))
                t = json.GetFloat("t");
            if (json.ContainsKey("transitionDuration"))
                transitionDuration = json.GetFloat("transitionDuration");
        }

        public override float Update()
        {
            if (lerping)
            {
                t += Time.deltaTime / transitionDuration;
                currentValue = Mathf.Lerp(start, target, ANFUtils.ApplyEasing(t, easing));

                if (t >= 1.0f)
                    lerping = false;
            }

            return currentValue;
        }
    }

    /// <summary>
    /// Represents a lerp instance for a vector2
    /// </summary>
    public class LerpInstanceVector2 : LerpInstance<Vector2>
    {
        public override void Load(JSON json)
        {
            if (json.ContainsKey("easing"))
                easing = (ANFLerpEase)json.GetInt("easing");
            if (json.ContainsKey("currentValue"))
                currentValue = json.GetJArray("currentValue").AsVector2();
            if (json.ContainsKey("lerping"))
                lerping = json.GetBool("lerping");
            if (json.ContainsKey("target"))
                target = json.GetJArray("target").AsVector2();
            if (json.ContainsKey("start"))
                start = json.GetJArray("start").AsVector2();
            if (json.ContainsKey("t"))
                t = json.GetFloat("t");
            if (json.ContainsKey("transitionDuration"))
                transitionDuration = json.GetFloat("transitionDuration");
        }

        public override Vector2 Update()
        {
            if (lerping)
            {
                t += Time.deltaTime / transitionDuration;
                currentValue = Vector2.Lerp(start, target, ANFUtils.ApplyEasing(t, easing));

                if (t >= 1.0f)
                    lerping = false;
            }

            return currentValue;
        }
    }

    /// <summary>
    /// Represents a lerp instance for a vector3
    /// </summary>
    public class LerpInstanceVector3 : LerpInstance<Vector3>
    {
        public override void Load(JSON json)
        {
            if (json.ContainsKey("easing"))
                easing = (ANFLerpEase)json.GetInt("easing");
            if (json.ContainsKey("currentValue"))
                currentValue = json.GetJArray("currentValue").AsVector3();
            if (json.ContainsKey("lerping"))
                lerping = json.GetBool("lerping");
            if (json.ContainsKey("target"))
                target = json.GetJArray("target").AsVector3();
            if (json.ContainsKey("start"))
                start = json.GetJArray("start").AsVector3();
            if (json.ContainsKey("t"))
                t = json.GetFloat("t");
            if (json.ContainsKey("transitionDuration"))
                transitionDuration = json.GetFloat("transitionDuration");
        }

        public override Vector3 Update()
        {
            if (lerping)
            {
                t += Time.deltaTime / transitionDuration;
                currentValue = Vector3.Lerp(start, target, ANFUtils.ApplyEasing(t, easing));

                if (t >= 1.0f)
                    lerping = false;
            }

            return currentValue;
        }
    }

    /// <summary>
    /// Represents a lerp instance for a color
    /// </summary>
    public class LerpInstanceColor : LerpInstance<Color>
    {
        public override void Load(JSON json)
        {
            if (json.ContainsKey("easing"))
                easing = (ANFLerpEase)json.GetInt("easing");
            if (json.ContainsKey("currentValue"))
                currentValue = json.GetJArray("currentValue").AsColor();
            if (json.ContainsKey("lerping"))
                lerping = json.GetBool("lerping");
            if (json.ContainsKey("target"))
                target = json.GetJArray("target").AsColor();
            if (json.ContainsKey("start"))
                start = json.GetJArray("start").AsColor();
            if (json.ContainsKey("t"))
                t = json.GetFloat("t");
            if (json.ContainsKey("transitionDuration"))
                transitionDuration = json.GetFloat("transitionDuration");
        }

        public override Color Update()
        {
            if (lerping)
            {
                t += Time.deltaTime / transitionDuration;
                currentValue = Color.Lerp(start, target, ANFUtils.ApplyEasing(t, easing));

                if (t >= 1.0f)
                    lerping = false;
            }

            return currentValue;
        }
    }

    /// <summary>
    /// Represents a lerp instance for a quaternion
    /// </summary>
    public class LerpInstanceQuaternion : LerpInstance<Quaternion>
    {
        public override void Load(JSON json)
        {
            if (json.ContainsKey("easing"))
                easing = (ANFLerpEase)json.GetInt("easing");
            if (json.ContainsKey("currentValue"))
                currentValue = json.GetJArray("currentValue").AsQuaternion();
            if (json.ContainsKey("lerping"))
                lerping = json.GetBool("lerping");
            if (json.ContainsKey("target"))
                target = json.GetJArray("target").AsQuaternion();
            if (json.ContainsKey("start"))
                start = json.GetJArray("start").AsQuaternion();
            if (json.ContainsKey("t"))
                t = json.GetFloat("t");
            if (json.ContainsKey("transitionDuration"))
                transitionDuration = json.GetFloat("transitionDuration");
        }

        public override Quaternion Update()
        {
            if (lerping)
            {
                t += Time.deltaTime / transitionDuration;
                currentValue = Quaternion.Lerp(start, target, ANFUtils.ApplyEasing(t, easing));

                if (t >= 1.0f)
                    lerping = false;
            }

            return currentValue;
        }
    }
}

