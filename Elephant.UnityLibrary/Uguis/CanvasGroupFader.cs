#nullable enable

using System.Collections;
using Elephant.UnityLibrary.Other;
using UnityEngine;

namespace Elephant.UnityLibrary.Uguis
{
	/// <summary>
	/// <see cref="CanvasGroup"/> fader.
	/// </summary>
	public class CanvasGroupFader : MonoBehaviour
	{
		/// <summary>CanvasGroup control reference.</summary>
		[Header("Fade Settings")]
		[Tooltip("CanvasGroup control reference.")] [SerializeField] private CanvasGroup _canvasGroup = null!;

		/// <summary>
		/// Default duration for fade operations in seconds.
		/// </summary>
		[Tooltip("Default duration for fade operations in seconds.")] [SerializeField] private float _defaultFadeDuration = 0.5f;

		/// <summary>
		/// Current fade coroutine reference, used to stop ongoing fades if a new fade is initiated.
		/// </summary>
		private Coroutine? _currentFadeCoroutine = null;

		/// <summary>
		/// Original alpha value of the CanvasGroup, stored on Awake or when StoreOriginalAlpha() is called.
		/// </summary>
		private float _originalAlpha = 1f;

		/// <summary>
		/// Whether the original alpha has been stored yet. This is set to true when StoreOriginalAlpha() is called.
		/// </summary>
		private bool _hasStoredOriginalAlpha = false;

		/// <summary>
		/// Alpha value to fade to when fading in.
		/// </summary>
		[Tooltip("Alpha value to fade to when fading in.")]
		public float FadeInTargetAlpha = 1f;

		/// <summary>
		/// Alpha value to fade to when fading out.
		/// </summary>
		[Tooltip("Alpha value to fade to when fading out.")]
		public float FadeOutTargetAlpha = 0f;

		/// <summary>
		/// Fade in easing type. This determines how the alpha value changes over time
		/// during a fade in operation.
		/// </summary>
		[Tooltip("Fade in easing type. This determines how the alpha value changes over time during a fade in operation.")]
		public EaseType FadeInEase = EaseType.Linear;

		/// <summary>
		/// Fade out easing type. This determines how the alpha value changes over time
		/// during a fade out operation.
		/// </summary>
		[Tooltip("Fade out easing type. This determines how the alpha value changes over time during a fade out operation.")]
		public EaseType FadeOutEase = EaseType.Linear;

		/// <summary>
		/// Disable interaction while fading. If true, the CanvasGroup will not be interactable during fade operations.
		/// </summary>
		[Tooltip("Disable interaction while fading. If true, the CanvasGroup will not be interactable during fade operations.")]
		public bool DisableInteractionWhileFading = true;

		/// <summary>
		/// Original alpha value stored at start.
		/// </summary>
		public float OriginalAlpha => _originalAlpha;

		/// <summary>
		/// Whether original alpha has been stored yet.
		/// </summary>
		public bool HasStoredOriginalAlpha => _hasStoredOriginalAlpha;

		/// <summary>
		/// Current alpha value of the CanvasGroup.
		/// </summary>
		public float CurrentAlpha => _canvasGroup != null ? _canvasGroup.alpha : 0f;

		/// <summary>
		/// Whether the CanvasGroup is currently fading.
		/// </summary>
		public bool IsFading => _currentFadeCoroutine != null;

		/// <summary>Awake.</summary>
		private void Awake()
		{
			// If no CanvasGroup is assigned, try to get one from this GameObject.
			if (_canvasGroup == null)
				_canvasGroup = GetComponent<CanvasGroup>();

			// If still null, add one.
			if (_canvasGroup == null)
			{
				Debug.LogError($"No CanvasGroup found on {gameObject.name}. Adding one now instead.");
				_canvasGroup = gameObject.AddComponent<CanvasGroup>();
			}

			// Store the original alpha on Awake.
			StoreOriginalAlpha();
		}

		/// <summary>On destroy.</summary>
		private void OnDestroy()
		{
			try
			{
				StopFade();
			}
			catch
			{
				// Ignore.
			}
		}

		#region Public Methods

		/// <summary>
		/// Store the current alpha as the original alpha.
		/// </summary>
		public void StoreOriginalAlpha()
		{
			if (_canvasGroup != null)
			{
				_originalAlpha = _canvasGroup.alpha;
				_hasStoredOriginalAlpha = true;
			}
		}

		/// <summary>
		/// Restore the original alpha instantly.
		/// </summary>
		public void RestoreOriginalAlpha()
		{
			if (_hasStoredOriginalAlpha)
			{
				SetAlpha(_originalAlpha);
			}
			else
			{
				Debug.LogWarning($"No original alpha stored for {gameObject.name}. Call {nameof(StoreOriginalAlpha)} first. Setting alpha to 0f instead.");
				SetAlpha(0f);
			}
		}

		/// <summary>
		/// Fade to the original alpha using default duration.
		/// </summary>
		public void FadeToOriginal()
		{
			if (_hasStoredOriginalAlpha)
			{
				FadeTo(_originalAlpha, _defaultFadeDuration);
			}
			else
			{
				Debug.LogWarning($"No original alpha stored for {gameObject.name}. Fading to 1f instead.");
				FadeIn();
			}
		}

		/// <summary>
		/// Fade to the original alpha with custom duration.
		/// </summary>
		public void FadeToOriginal(float duration)
		{
			if (_hasStoredOriginalAlpha)
			{
				FadeTo(_originalAlpha, duration);
			}
			else
			{
				Debug.LogWarning($"[CanvasGroupFader] No original alpha stored for {gameObject.name}. Fading to 1 instead.");
				FadeIn(duration);
			}
		}

		/// <summary>
		/// Fade in to the <see cref="FadeInTargetAlpha"/> using the default duration.
		/// </summary>
		public void FadeIn()
		{
			FadeTo(FadeInTargetAlpha, _defaultFadeDuration);
		}

		/// <summary>
		/// Fade in to the <see cref="FadeInTargetAlpha"/> with a custom duration.
		/// </summary>
		public void FadeIn(float duration)
		{
			FadeTo(FadeInTargetAlpha, duration);
		}

		/// <summary>
		/// Fade out using the default duration (to the target fade alpha).
		/// </summary>
		public void FadeOut()
		{
			FadeTo(FadeOutTargetAlpha, _defaultFadeDuration);
		}

		/// <summary>
		/// Fade out with a custom duration (to the target fade alpha).
		/// </summary>
		public void FadeOut(float duration)
		{
			FadeTo(FadeOutTargetAlpha, duration);
		}

		/// <summary>
		/// Fade to a specific alpha value.
		/// </summary>
		public void FadeTo(float targetAlpha, float duration)
		{
			StopFade();
			if (_canvasGroup == null)
				return;

			targetAlpha = Mathf.Clamp01(targetAlpha);
			duration = Mathf.Max(0f, duration);
			if (duration == 0f)
			{
				SetAlpha(targetAlpha);
				return;
			}

			// If we're already at the target, just set it and return.
			if (_canvasGroup != null && Mathf.Approximately(_canvasGroup.alpha, targetAlpha))
			{
				if (DisableInteractionWhileFading)
					SetInteractionState(targetAlpha >= 0.99f);
				return;
			}

			// Stop any ongoing fade.
			if (_currentFadeCoroutine != null)
			{
				StopCoroutine(_currentFadeCoroutine);
				_currentFadeCoroutine = null;
			}

			// Start new fade.
			_currentFadeCoroutine = StartCoroutine(FadeCoroutine(targetAlpha, duration));
		}

		/// <summary>
		/// Sets the interaction state of the CanvasGroup.
		/// </summary>
		/// <param name="enabled">Whether interaction should be enabled.</param>
		// Keep the parameter name for callers using named arguments.
		// ReSharper disable once ParameterHidesMember
		public void SetInteractionState(bool enabled)
		{
			if (_canvasGroup != null)
			{
				_canvasGroup.interactable = enabled;
				_canvasGroup.blocksRaycasts = enabled;
			}
		}

		/// <summary>
		/// Immediately set alpha without animation.
		/// Does nothing if <see cref="_canvasGroup"/> is null.
		/// </summary>
		public void SetAlpha(float alpha)
		{
			if (_canvasGroup == null)
				return;

			if (_currentFadeCoroutine != null)
			{
				StopCoroutine(_currentFadeCoroutine);
				_currentFadeCoroutine = null;
			}

			alpha = Mathf.Clamp01(alpha);
			_canvasGroup.alpha = alpha;

			// Enable interaction if fully visible.
			if (DisableInteractionWhileFading)
				SetInteractionState(alpha >= 0.99f);
		}

		/// <summary>
		/// Instantly show (alpha = 1, interactable)
		/// </summary>
		public void Show()
		{
			SetAlpha(1f);
		}

		/// <summary>
		/// Instantly hide (alpha = target fade alpha, non-interactable)
		/// </summary>
		public void Hide()
		{
			SetAlpha(FadeOutTargetAlpha);
		}

		/// <summary>
		/// Instantly hide completely (alpha = 0, non-interactable)
		/// </summary>
		public void HideCompletely()
		{
			SetAlpha(0f);
		}

		/// <summary>
		/// Stop any ongoing fade animation
		/// </summary>
		public void StopFade()
		{
			if (_currentFadeCoroutine != null)
			{
				StopCoroutine(_currentFadeCoroutine);
				_currentFadeCoroutine = null;
			}
		}

		#endregion

		/// <summary>
		/// Coroutine that handles the fade animation over time.
		/// </summary>
		private IEnumerator FadeCoroutine(float targetAlpha, float duration)
		{
			// Sanity check.
			if (this == null || _canvasGroup == null)
			{
				_currentFadeCoroutine = null;
				yield break;
			}

			// Store the starting alpha BEFORE any changes.
			float startAlpha = _canvasGroup.alpha;
			float actualTarget = Mathf.Clamp01(targetAlpha);

			// Check if we're actually changing
			bool isFadingIn = actualTarget > startAlpha;
			bool isFadingOut = actualTarget < startAlpha;
			bool isSame = Mathf.Approximately(actualTarget, startAlpha);

			// Determine which easing to use based on fade direction.
			EaseType easeType = isFadingIn ? FadeInEase : FadeOutEase;

			// Only handle interaction if we're actually fading.
			if ((isFadingIn || isFadingOut) && DisableInteractionWhileFading)
			{
				SetInteractionState(false);
			}

			// If duration is zero or negative, snap to target.
			if (duration <= 0f || isSame)
			{
				_canvasGroup.alpha = actualTarget;
				if (DisableInteractionWhileFading)
					SetInteractionState(actualTarget >= 0.99f);
				_currentFadeCoroutine = null;
				yield break;
			}

			float elapsed = 0f;

			while (elapsed < duration)
			{
				// Check if still valid each frame.
				if (this == null || _canvasGroup == null)
				{
					_currentFadeCoroutine = null;
					yield break;
				}

				elapsed += Time.deltaTime;
				float t = Mathf.Clamp01(elapsed / duration);

				// Apply the selected easing.
				float easedT = ApplyEase(t, easeType);

				// Lerp from startAlpha to actualTarget using the eased time.
				_canvasGroup.alpha = Mathf.Lerp(startAlpha, actualTarget, easedT);

				yield return null;
			}

			// Ensure we hit the exact target.
			_canvasGroup.alpha = actualTarget;
			if (DisableInteractionWhileFading)
				SetInteractionState(actualTarget >= 0.99f);

			_currentFadeCoroutine = null;
		}

		/// <summary>
		/// Applies the specified easing to a normalized time value (0-1).
		/// </summary>
		/// <param name="t">Normalized time value (0 = start, 1 = end).</param>
		/// <param name="easeType">Easing type to apply.</param>
		/// <returns>Eased value between 0 and 1f.</returns>
		// Exact endpoint checks preserve the defined easing values at zero and one.
		// ReSharper disable CompareOfFloatsByEqualityOperator
		private float ApplyEase(float t, EaseType easeType)
		{
			// Ease Out Bounce helper.
			static float EaseOutBounce(float x)
			{
				const float n1 = 7.5625f;
				const float d1 = 2.75f;

				if (x < 1f / d1)
					return n1 * x * x;
				else if (x < 2f / d1)
					return n1 * (x -= 1.5f / d1) * x + 0.75f;
				else if (x < 2.5f / d1)
					return n1 * (x -= 2.25f / d1) * x + 0.9375f;
				else
					return n1 * (x -= 2.625f / d1) * x + 0.984375f;
			}

			switch (easeType)
			{
				// Linear
				case EaseType.Linear:
					return t;

				// Smooth steps
				case EaseType.SmoothStep:
					return t * t * (3f - 2f * t);
				case EaseType.SmootherStep:
					return t * t * t * (t * (t * 6f - 15f) + 10f);

				// Ease In.
				case EaseType.EaseIn:
				case EaseType.EaseInQuad:
					return t * t;
				case EaseType.EaseInCubic:
					return t * t * t;
				case EaseType.EaseInQuart:
					return t * t * t * t;
				case EaseType.EaseInQuint:
					return t * t * t * t * t;
				case EaseType.EaseInSine:
					return 1f - Mathf.Cos((t * Mathf.PI) / 2f);
				case EaseType.EaseInExpo:
					return t == 0f ? 0f : Mathf.Pow(2f, 10f * t - 10f);
				case EaseType.EaseInCirc:
					return 1f - Mathf.Sqrt(1f - t * t);
				case EaseType.EaseInBack:
					{
						float c1 = 1.70158f;
						float c3 = c1 + 1f;
						return c3 * t * t * t - c1 * t * t;
					}
				case EaseType.EaseInElastic:
					{
						if (t == 0f || t == 1f)
							return t;
						float c4 = (2f * Mathf.PI) / 3f;
						return -Mathf.Pow(2f, 10f * t - 10f) * Mathf.Sin((t * 10f - 10.75f) * c4);
					}
				case EaseType.EaseInBounce:
					return 1f - EaseOutBounce(1f - t);

				// Ease Out.
				case EaseType.EaseOut:
				case EaseType.EaseOutQuad:
					return 1f - (1f - t) * (1f - t);
				case EaseType.EaseOutCubic:
					return 1f - Mathf.Pow(1f - t, 3f);
				case EaseType.EaseOutQuart:
					return 1f - Mathf.Pow(1f - t, 4f);
				case EaseType.EaseOutQuint:
					return 1f - Mathf.Pow(1f - t, 5f);
				case EaseType.EaseOutSine:
					return Mathf.Sin((t * Mathf.PI) / 2f);
				case EaseType.EaseOutExpo:
					return t == 1f ? 1f : 1f - Mathf.Pow(2f, -10f * t);
				case EaseType.EaseOutCirc:
					return Mathf.Sqrt(1f - Mathf.Pow(t - 1f, 2f));
				case EaseType.EaseOutBack:
					{
						float c1 = 1.70158f;
						float c3 = c1 + 1f;
						return 1f + c3 * Mathf.Pow(t - 1f, 3f) + c1 * Mathf.Pow(t - 1f, 2f);
					}
				case EaseType.EaseOutElastic:
					{
						if (t == 0f || t == 1f) return t;
						float c4 = (2f * Mathf.PI) / 3f;
						return Mathf.Pow(2f, -10f * t) * Mathf.Sin((t * 10f - 0.75f) * c4) + 1f;
					}
				case EaseType.EaseOutBounce:
					return EaseOutBounce(t);

				// Ease In Out.
				case EaseType.EaseInOut:
				case EaseType.EaseInOutQuad:
					return t < 0.5f ? 2f * t * t : 1f - Mathf.Pow(-2f * t + 2f, 2f) / 2f;
				case EaseType.EaseInOutCubic:
					return t < 0.5f ? 4f * t * t * t : 1f - Mathf.Pow(-2f * t + 2f, 3f) / 2f;
				case EaseType.EaseInOutQuart:
					return t < 0.5f ? 8f * t * t * t * t : 1f - Mathf.Pow(-2f * t + 2f, 4f) / 2f;
				case EaseType.EaseInOutQuint:
					return t < 0.5f ? 16f * t * t * t * t * t : 1f - Mathf.Pow(-2f * t + 2f, 5f) / 2f;
				case EaseType.EaseInOutSine:
					return -(Mathf.Cos(Mathf.PI * t) - 1f) / 2f;
				case EaseType.EaseInOutExpo:
					return t == 0f ? 0f : t == 1f ? 1f : t < 0.5f ? Mathf.Pow(2f, 20f * t - 10f) / 2f : (2f - Mathf.Pow(2f, -20f * t + 10f)) / 2f;
				case EaseType.EaseInOutCirc:
					return t < 0.5f ? (1f - Mathf.Sqrt(1f - Mathf.Pow(2f * t, 2f))) / 2f : (Mathf.Sqrt(1f - Mathf.Pow(-2f * t + 2f, 2f)) + 1f) / 2f;
				case EaseType.EaseInOutBack:
					{
						float c1 = 1.70158f;
						float c2 = c1 * 1.525f;
						return t < 0.5f
							? (Mathf.Pow(2f * t, 2f) * ((c2 + 1f) * 2f * t - c2)) / 2f
							: (Mathf.Pow(2f * t - 2f, 2f) * ((c2 + 1f) * (t * 2f - 2f) + c2) + 2f) / 2f;
					}
				case EaseType.EaseInOutElastic:
					{
						if (t == 0f || t == 1f) return t;
						float c5 = (2f * Mathf.PI) / 4.5f;
						return t < 0.5f
							? -(Mathf.Pow(2f, 20f * t - 10f) * Mathf.Sin((20f * t - 11.125f) * c5)) / 2f
							: (Mathf.Pow(2f, -20f * t + 10f) * Mathf.Sin((20f * t - 11.125f) * c5)) / 2f + 1f;
					}
				case EaseType.EaseInOutBounce:
					return t < 0.5f
						? (1f - EaseOutBounce(1f - 2f * t)) / 2f
						: (1f + EaseOutBounce(2f * t - 1f)) / 2f;

				default:
					return t; // Fallback to linear.
			}
		}
		// ReSharper restore CompareOfFloatsByEqualityOperator
	}
}
