using ANF.Persistent;
using UnityEngine;


namespace ANF.Utils
{
	/// <summary>
	/// General ANF Utilities
	/// </summary>
	public class ANFUtils
	{

		/// <summary>
		/// Checks the result of the operation
		/// </summary>
		/// <param name="left">Left value</param>
		/// <param name="right">Right value</param>
		/// <param name="oper">The Operator</param>
		/// <returns>The result</returns>
		public static bool IsCheckOkay(int left, int right, string oper)
		{
			switch (oper)
			{
				case "==":
					return left == right;
				case ">":
					return left > right;
				case "<":
					return left < right;
				case ">=":
					return left >= right;
				case "<=":
					return left <= right;
				case "!=":
					return left != right;
			}

			return false;
		}

		/// <summary>
		/// Implementation for the if content check
		/// </summary>
		/// <param name="line">The current line to parse</param>
		/// <param name="container">The variable container</param>
		/// <param name="result">The out result</param>
		/// <returns>True if no problem was encountered</returns>
		public static bool CheckIfContentImpl(string line, PlayerVariableContainer container, out bool result)
		{
			result = true;
			bool isAnd = true;
			bool tmpResult;

			string[] operators = new string[] { "==", "<=", ">=", "<", ">", "!=" };

			string[] split = line.Split("&&");
			if (split.Length == 1)
			{
				result = false;
				isAnd = false;
				split = line.Split("||");
			}

			foreach (string part in split)
			{
				foreach (string oper in operators)
				{
					if (part.Contains(oper))
					{
						string[] parametersSplit = part.Split(oper);
						if (parametersSplit.Length != 2)
						{
							result = false;
							return false;
						}

						string left = parametersSplit[0].Replace(" ", "");
						string right = parametersSplit[1].Replace(" ", "");

						int valueLeft;
						int valueRight;

						if (container == null || !container.GetVariable(left, out valueLeft))
						{
							if (!int.TryParse(left, out valueLeft))
							{
								result = false;
								return false;
							}
						}

						if (container == null || !container.GetVariable(right, out valueRight))
						{
							if (!int.TryParse(right, out valueRight))
							{
								result = false;
								return false;
							}
						}

						tmpResult = IsCheckOkay(valueLeft, valueRight, oper);

						if (!tmpResult && isAnd)
						{
							result = false;
							break;
						}
						else if (tmpResult && !isAnd)
						{
							result = true;
							break;
						}

						break;
					}
				}
			}
			return true;
		}

		public static ANFLerpEase ParseEasing(string strEase)
		{
			if (string.IsNullOrEmpty(strEase))
				return ANFLerpEase.None;

			string lower = strEase.ToLower();

			switch (lower)
			{
				case "null":
				case "none":
					return ANFLerpEase.None;
				case "insine":
					return ANFLerpEase.InSine;
				case "outsine":
					return ANFLerpEase.OutSine;
				case "inoutsine":
					return ANFLerpEase.InOutSine;
				case "inquad":
					return ANFLerpEase.InQuad;
				case "outquad":
					return ANFLerpEase.OutQuad;
				case "inoutquad":
					return ANFLerpEase.InOutQuad;
				case "incubic":
					return ANFLerpEase.InCubic;
				case "outcubic":
					return ANFLerpEase.OutCubic;
				case "inoutcubic":
					return ANFLerpEase.InOutCubic;
				case "inquart":
					return ANFLerpEase.InQuart;
				case "outquart":
					return ANFLerpEase.OutQuart;
				case "inoutquart":
					return ANFLerpEase.InOutQuart;
				case "inquint":
					return ANFLerpEase.InQuint;
				case "outquint":
					return ANFLerpEase.OutQuint;
				case "inoutquint":
					return ANFLerpEase.InOutQuint;
				case "inexpo":
					return ANFLerpEase.InExpo;
				case "outexpo":
					return ANFLerpEase.OutExpo;
				case "inoutexpo":
					return ANFLerpEase.InOutExpo;
				case "incirc":
					return ANFLerpEase.InCirc;
				case "outcirc":
					return ANFLerpEase.OutCirc;
				case "inoutcirc":
					return ANFLerpEase.InOutCirc;
				case "inback":
					return ANFLerpEase.InBack;
				case "outback":
					return ANFLerpEase.OutBack;
				case "inoutback":
					return ANFLerpEase.InOutBack;
				case "inelastic":
					return ANFLerpEase.InElastic;
				case "outelastic":
					return ANFLerpEase.OutElastic;
				case "inoutelastic":
					return ANFLerpEase.InOutElastic;
				case "inbounce":
					return ANFLerpEase.InBounce;
				case "outbounce":
					return ANFLerpEase.OutBounce;
				case "inoutbounce":
					return ANFLerpEase.InOutBounce;
			}

			return ANFLerpEase.None;
		}


		/// <summary>
		/// Applies easing to a lerp value
		/// </summary>
		/// <param name="t">The lerp value</param>
		/// <param name="easing">The easing to use</param>
		/// <returns>The eased lerp</returns>
		public static float ApplyEasing(float t, ANFLerpEase easing)
		{
			switch (easing)
			{
				case ANFLerpEase.None:
					return t;
				case ANFLerpEase.InSine:
					return 1f - Mathf.Cos((t * Mathf.PI) / 2f);
				case ANFLerpEase.OutSine:
					return Mathf.Sin((t * Mathf.PI) / 2f);
				case ANFLerpEase.InOutSine:
					return -(Mathf.Cos(Mathf.PI * t) - 1f) / 2f;
				case ANFLerpEase.InQuad:
					return 1f - (1f - t) * (1f - t);
				case ANFLerpEase.OutQuad:
					return 1f - (1f - t) * (1f - t);
				case ANFLerpEase.InOutQuad:
					return t < 0.5f ? 2f * t * t : 1f - Mathf.Pow(-2f * t + 2f, 2) / 2f;
				case ANFLerpEase.InCubic:
					return t * t * t;
				case ANFLerpEase.OutCubic:
					return 1f - Mathf.Pow(1f - t, 3);
				case ANFLerpEase.InOutCubic:
					return t < 0.5 ? 4f * t * t * t : 1f - Mathf.Pow(-2f * t + 2f, 3) / 2f;
				case ANFLerpEase.InQuart:
					return t * t * t * t;
				case ANFLerpEase.OutQuart:
					return 1f - Mathf.Pow(1f - t, 4);
				case ANFLerpEase.InOutQuart:
					return t < 0.5 ? 8f * t * t * t * t : 1f - Mathf.Pow(-2f * t + 2f, 4) / 2f;
				case ANFLerpEase.InQuint:
					return t * t * t * t * t;
				case ANFLerpEase.OutQuint:
					return 1f - Mathf.Pow(1f - t, 5f);
				case ANFLerpEase.InOutQuint:
					return t < 0.5 ? 16f * t * t * t * t * t : 1f - Mathf.Pow(-2f * t + 2f, 5f) / 2f;
				case ANFLerpEase.InExpo:
					return t == 0.0f ? 0f : Mathf.Pow(2f, 10f * t - 10f);
				case ANFLerpEase.OutExpo:
					return t == 1.0f ? 1.0f : 1.0f - Mathf.Pow(2f, -10f * t);
				case ANFLerpEase.InOutExpo:
					return t == 0.0f
					  ? 0f
					  : t == 1.0f
					  ? 1f
					  : t < 0.5 ? Mathf.Pow(2f, 20f * t - 10f) / 2f
					  : (2f - Mathf.Pow(2f, -20f * t + 10f)) / 2f;
				case ANFLerpEase.InCirc:
					return 1f - Mathf.Sqrt(1f - Mathf.Pow(t, 2f));
				case ANFLerpEase.OutCirc:
					return Mathf.Sqrt(1f - Mathf.Pow(t - 1f, 2f));
				case ANFLerpEase.InOutCirc:
					return t < 0.5
					  ? (1f - Mathf.Sqrt(1f - Mathf.Pow(2f * t, 2f))) / 2f
					  : (Mathf.Sqrt(1f - Mathf.Pow(-2f * t + 2f, 2f)) + 1f) / 2f;
				case ANFLerpEase.InBack:
					return 2.70158f * t * t * t - 1.70158f * t * t;
				case ANFLerpEase.OutBack:
					return 1f + 2.70158f * Mathf.Pow(t - 1f, 3f) + 1.70158f * Mathf.Pow(t - 1f, 2f);
				case ANFLerpEase.InOutBack:
					const float c1 = 1.70158f;
					const float c2 = c1 * 1.525f;

					return t < 0.5
					  ? (Mathf.Pow(2f * t, 2f) * ((c2 + 1f) * 2f * t - c2)) / 2f
					  : (Mathf.Pow(2f * t - 2f, 2f) * ((c2 + 1f) * (t * 2f - 2f) + c2) + 2f) / 2f;
				case ANFLerpEase.InElastic:
					return t == 0.0f
					  ? 0f
					  : t == 1.0f
					  ? 1f
					  : -Mathf.Pow(2f, 10f * t - 10f) * Mathf.Sin((t * 10f - 10.75f) * (2f * Mathf.PI) / 3f);
				case ANFLerpEase.OutElastic:
					return t == 0.0f
					  ? 0f
					  : t == 1f
					  ? 1f
					  : Mathf.Pow(2f, -10f * t) * Mathf.Sin((t * 10f - 0.75f) * (2f * Mathf.PI) / 3f) + 1f;
				case ANFLerpEase.InOutElastic:
					const float c5 = (2f * Mathf.PI) / 4.5f;

					return t == 0.0f
					  ? 0f
					  : t == 1.0f
					  ? 1f
					  : t < 0.5
					  ? -(Mathf.Pow(2f, 20f * t - 10f) * Mathf.Sin((20f * t - 11.125f) * c5)) / 2f
					  : (Mathf.Pow(2f, -20f * t + 10f) * Mathf.Sin((20f * t - 11.125f) * c5)) / 2f + 1f;
				case ANFLerpEase.InBounce:
					return 1 - EaseOutBounce(1f - t);
				case ANFLerpEase.OutBounce:
					return EaseOutBounce(t);
				case ANFLerpEase.InOutBounce:
					return t < 0.5
						? (1f - EaseOutBounce(1f - 2f * t)) / 2f
						: (1f + EaseOutBounce(2f * t - 1f)) / 2f;
			}

			return t;
		}

		private static float EaseOutBounce(float t)
		{
			const float n1 = 7.5625f;
			const float d1 = 2.75f;

			if (t < 1f / d1)
			{
				return n1 * t * t;
			}
			else if (t < 2f / d1)
			{
				return n1 * (t -= 1.5f / d1) * t + 0.75f;
			}
			else if (t < 2.5 / d1)
			{
				return n1 * (t -= 2.25f / d1) * t + 0.9375f;
			}
			else
			{
				return n1 * (t -= 2.625f / d1) * t + 0.984375f;
			}
		}
	}
}