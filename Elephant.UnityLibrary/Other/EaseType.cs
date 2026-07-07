namespace Elephant.UnityLibrary.Other
{
#nullable enable

	/// <summary>
	/// Easing types.
	/// </summary>
	/// <remarks>
	/// Each easing type produces a different acceleration/deceleration curve
	/// that can be applied to for examlpe alpha, position, scale, or any
	/// other animatable property.
	/// </remarks>
	public enum EaseType
	{
		/// <summary>
		/// Linear easing: constant speed from start to finish.
		/// </summary>
		/// <remarks>
		/// No acceleration or deceleration. The value changes at a constant rate.
		/// This is the simplest easing but can feel robotic or unnatural.
		/// </remarks>
		Linear = 0,

		/// <summary>
		/// Ease in: starts slow and accelerates toward the end.
		/// </summary>
		/// <remarks>
		/// Also known as "ease-in" or "accelerate". The animation starts slowly
		/// and then speeds up. This is useful for objects that are leaving the
		/// screen or fading out.
		/// </remarks>
		EaseIn,

		/// <summary>
		/// Ease in back: starts by moving backward then accelerates forward.
		/// </summary>
		/// <remarks>
		/// Creates a "pull back" effect where the value moves slightly in the
		/// opposite direction before accelerating toward the target. Useful for
		/// dramatic entrances or loading animations.
		/// </remarks>
		EaseInBack,

		/// <summary>
		/// Ease in bounce: bounces at the beginning before settling.
		/// </summary>
		/// <remarks>
		/// Creates a bouncing effect at the start of the animation. The value
		/// oscillates around the starting point before moving toward the target.
		/// Useful for attention-grabbing entrances.
		/// </remarks>
		EaseInBounce,

		/// <summary>
		/// Ease in circ: accelerates with circular curve.
		/// </summary>
		/// <remarks>
		/// Circular acceleration. The value starts slow and accelerates with a
		/// circular curve. Creates a unique "speeding up" effect.
		/// </remarks>
		EaseInCirc,

		/// <summary>
		/// Ease in cubic: accelerates with cubic curve.
		/// </summary>
		/// <remarks>
		/// A cubic acceleration curve that starts slow and accelerates smoothly.
		/// Good for dramatic builds or slow reveals.
		/// </remarks>
		EaseInCubic,

		/// <summary>
		/// Ease in elastic: oscillates at the beginning then moves to target.
		/// </summary>
		/// <remarks>
		/// Creates an elastic effect where the value oscillates around the starting
		/// point before moving toward the target. Useful for dramatic builds or charges.
		/// </remarks>
		EaseInElastic,

		/// <summary>
		/// Ease in expo: accelerates exponentially (very slow then very fast).
		/// </summary>
		/// <remarks>
		/// Exponential acceleration. The value starts extremely slow and accelerates
		/// very quickly. Creates a dramatic "speed up" effect. Useful for objects
		/// that need to appear to launch forward.
		/// </remarks>
		EaseInExpo,

		/// <summary>
		/// Ease in out: starts slow, speeds up, then slows down.
		/// </summary>
		/// <remarks>
		/// Combines both ease-in and ease-out. The animation starts slowly,
		/// accelerates through the middle, and decelerates at the end.
		/// This is often considered the most natural and pleasing easing for UI transitions.
		/// </remarks>
		EaseInOut,

		/// <summary>
		/// Ease in out back: pulls back, accelerates, then overshoots and settles.
		/// </summary>
		/// <remarks>
		/// Combines both ease-in-back and ease-out-back for a dramatic "whip" effect.
		/// The value moves backward, then forward overshooting the target, then settles.
		/// Great for high-impact UI animations.
		/// </remarks>
		EaseInOutBack,

		/// <summary>
		/// Ease in out bounce: bounces at both the start and end.
		/// </summary>
		/// <remarks>
		/// Combines bounce effects at both the beginning and end of the animation.
		/// Creates a very playful and energetic feel. Use sparingly for maximum impact.
		/// </remarks>
		EaseInOutBounce,

		/// <summary>
		/// Ease in out circ: accelerates then decelerates with circular curve.
		/// </summary>
		/// <remarks>
		/// Circular version of ease-in-out. Provides unique acceleration and
		/// deceleration curves that feel different from power or sine eases.
		/// </remarks>
		EaseInOutCirc,

		/// <summary>
		/// Ease in out cubic: accelerates then decelerates with cubic curve.
		/// </summary>
		/// <remarks>
		/// Cubic version of ease-in-out. Provides smooth acceleration and deceleration
		/// with a gentle curve. This is often considered the "golden standard" for UI animations.
		/// </remarks>
		EaseInOutCubic,

		/// <summary>
		/// Ease in out elastic: oscillates at both the start and end.
		/// </summary>
		/// <remarks>
		/// Combines elastic effects at both the beginning and end of the animation.
		/// Creates a very dramatic and "springy" feel. Best used for hero animations
		/// or high-impact transitions.
		/// </remarks>
		EaseInOutElastic,

		/// <summary>
		/// Ease in out expo: accelerates then decelerates exponentially.
		/// </summary>
		/// <remarks>
		/// Exponential version of ease-in-out. Provides dramatic acceleration and
		/// deceleration. Creates a very "cinematic" feel.
		/// </remarks>
		EaseInOutExpo,

		/// <summary>
		/// Ease in out quad: accelerates then decelerates with quadratic curve.
		/// </summary>
		/// <remarks>
		/// Quadratic version of ease-in-out. Faster acceleration and deceleration
		/// than cubic variants. Good for quick, snappy transitions.
		/// </remarks>
		EaseInOutQuad,

		/// <summary>
		/// Ease in out quart: accelerates then decelerates with quartic curve.
		/// </summary>
		/// <remarks>
		/// Quartic version of ease-in-out. Provides very smooth acceleration and
		/// deceleration with a gentle curve. Ideal for premium, polished transitions.
		/// </remarks>
		EaseInOutQuart,

		/// <summary>
		/// Ease in out quint: accelerates then decelerates with quintic curve.
		/// </summary>
		/// <remarks>
		/// Quintic version of ease-in-out. Provides extremely smooth acceleration
		/// and deceleration. The gold standard for the smoothest, most polished
		/// UI animations.
		/// </remarks>
		EaseInOutQuint,

		/// <summary>
		/// Ease in out sine: accelerates then decelerates with sine curve.
		/// </summary>
		/// <remarks>
		/// Sine version of ease-in-out. Provides smooth, organic acceleration and
		/// deceleration. The most natural and organic feeling of all the eases.
		/// </remarks>
		EaseInOutSine,

		/// <summary>
		/// Ease in quad: accelerates with quadratic curve.
		/// </summary>
		/// <remarks>
		/// A quadratic acceleration curve. The value starts slow and accelerates
		/// quadratically. Similar to EaseIn but with a slightly different curve.
		/// </remarks>
		EaseInQuad,

		/// <summary>
		/// Ease in quart: accelerates with quartic curve.
		/// </summary>
		/// <remarks>
		/// A quartic acceleration curve that starts very slow and accelerates smoothly.
		/// Creates a dramatic build-up effect.
		/// </remarks>
		EaseInQuart,

		/// <summary>
		/// Ease in quint: accelerates with quintic curve.
		/// </summary>
		/// <remarks>
		/// A quintic acceleration curve that starts extremely slow and accelerates
		/// smoothly. Creates a very dramatic and extended build-up effect.
		/// </remarks>
		EaseInQuint,

		/// <summary>
		/// Ease in sine: accelerates with sine curve.
		/// </summary>
		/// <remarks>
		/// Sine-based acceleration. The value starts slow and accelerates gently
		/// with a smooth, organic curve. Natural feeling for UI animations.
		/// </remarks>
		EaseInSine,

		/// <summary>
		/// Ease out: starts fast and decelerates toward the end.
		/// </summary>
		/// <remarks>
		/// Also known as "ease-out" or "decelerate". The animation starts quickly
		/// and then slows down. This is useful for objects that are entering the
		/// screen or fading in.
		/// </remarks>
		EaseOut,

		/// <summary>
		/// Ease out back: overshoots the target and then settles back.
		/// </summary>
		/// <remarks>
		/// Creates a "springy" or "rubber band" effect where the value overshoots
		/// the target and then bounces back. Useful for playful or attention-grabbing
		/// animations like notifications or popups.
		/// </remarks>
		EaseOutBack,

		/// <summary>
		/// Ease out bounce: bounces at the end to simulate a bouncing ball.
		/// </summary>
		/// <remarks>
		/// Creates a bouncing effect when reaching the target value. The value
		/// oscillates around the target with decreasing amplitude until it settles.
		/// Perfect for playful UI elements like badges, icons, or notifications.
		/// </remarks>
		EaseOutBounce,

		/// <summary>
		/// Ease out circ: decelerates with circular curve (fast start, slow end).
		/// </summary>
		/// <remarks>
		/// Circular deceleration. The value starts fast and decelerates with a
		/// circular curve. Creates a dramatic "slowing down" effect with a unique
		/// feel different from exponential or power curves.
		/// </remarks>
		EaseOutCirc,

		/// <summary>
		/// Ease out cubic: decelerates with cubic curve (gentler than quad).
		/// </summary>
		/// <remarks>
		/// A cubic deceleration curve that starts fast and decelerates smoothly.
		/// The gentler curve makes for very natural-looking fades and movements.
		/// </remarks>
		EaseOutCubic,

		/// <summary>
		/// Ease out elastic: overshoots and oscillates with decreasing amplitude.
		/// </summary>
		/// <remarks>
		/// Creates a "rubber band" or "elastic" effect that oscillates around the
		/// target value with decreasing amplitude, like a spring that's been stretched
		/// and released. Excellent for "juicy" UI feedback.
		/// </remarks>
		EaseOutElastic,

		/// <summary>
		/// Ease out expo: decelerates exponentially (very fast then very slow).
		/// </summary>
		/// <remarks>
		/// Exponential deceleration. The value starts extremely fast and decelerates
		/// very slowly. Creates a dramatic "slow down" effect. Useful for objects
		/// that need to appear to glide to a stop.
		/// </remarks>
		EaseOutExpo,

		/// <summary>
		/// Ease out quad: decelerates with quadratic curve (smoother than standard ease-out).
		/// </summary>
		/// <remarks>
		/// A smoother deceleration curve than standard ease-out. The value starts
		/// fast and decelerates quadratically. Useful for smooth, natural-feeling
		/// fades that don't need the gentleness of cubic easing.
		/// </remarks>
		EaseOutQuad,

		/// <summary>
		/// Ease out quart: decelerates with quartic curve (extra smooth).
		/// </summary>
		/// <remarks>
		/// A quartic deceleration curve that provides even smoother deceleration
		/// than cubic. The value starts very fast and decelerates very smoothly.
		/// Excellent for premium, polished UI experiences.
		/// </remarks>
		EaseOutQuart,

		/// <summary>
		/// Ease out quint: decelerates with quintic curve (extremely smooth).
		/// </summary>
		/// <remarks>
		/// A quintic deceleration curve that provides extremely smooth deceleration.
		/// The value starts very fast and decelerates very gently. Best for the
		/// smoothest, most premium UI animations.
		/// </remarks>
		EaseOutQuint,

		/// <summary>
		/// Ease out sine: decelerates with sine curve (gentle and smooth).
		/// </summary>
		/// <remarks>
		/// Sine-based deceleration. The value starts fast and decelerates gently
		/// with a smooth, organic curve. Very natural feeling for UI animations.
		/// </remarks>
		EaseOutSine,

		/// <summary>
		/// Smooth step easing: gentle acceleration and deceleration.
		/// </summary>
		/// <remarks>
		/// Hermite interpolation (3t² - 2t³) that starts slow, speeds up in the middle,
		/// and slows down at the end. This is the standard "smooth" easing used in
		/// many UI frameworks and is a good default choice for most fades.
		/// </remarks>
		SmoothStep,

		/// <summary>
		/// Smoother step easing: even more gentle acceleration and deceleration.
		/// </summary>
		/// <remarks>
		/// Quintic interpolation (6t⁵ - 15t⁴ + 10t³) that provides even smoother
		/// acceleration and deceleration than SmoothStep. Useful for premium
		/// UI experiences where you want extra smoothness.
		/// </remarks>
		SmootherStep,
	}
}
