using System;
using Elephant.UnityLibrary.Other;

namespace Elephant.UnityLibrary.Extensions
{
	/// <summary>
	/// <see cref="Enum"/> extensions.
	/// </summary>
	public static class EnumExtensions
	{
		#region Add/Remove flags

		/// <summary>
		/// Adds the specified flags to the enum value.
		/// </summary>
		/// <typeparam name="TEnum">Enum type (must have FlagsAttribute).</typeparam>
		/// <param name="value">Enum value to modify.</param>
		/// <param name="flags">Flags to add.</param>
		/// <returns>New enum value with the flags added.</returns>
		/// <remarks>Multiple flags can be added. Example: [<![CDATA[SomeVariable.AddFlags(MyFlags.B | MyFlags.C | MyFlags.D);]]> </remarks>
		/// <exception cref="ArgumentException">Thrown when T doesn't have the FlagsAttribute.</exception>
		public static TEnum AddFlags<TEnum>(this TEnum value, TEnum flags)
			where TEnum : struct, Enum
		{
			if (!Utils.IsFlaggedType<TEnum>())
				throw new ArgumentException($"Enum type {typeof(TEnum)} must have the FlagsAttribute.");

			ulong v = ToBits(value);
			ulong f = ToBits(flags);
			return (TEnum)Enum.ToObject(typeof(TEnum), v | f);
		}


		/// <summary>
		/// Returns true if the enum type has the <see cref="FlagsAttribute"/> [Flags] applied.
		/// </summary>
		/// <typeparam name="TEnumType">Enum type to check.</typeparam>
		/// <param name="value">Enum value to check the type of.</param>
#pragma warning disable IDE0060 // Remove unused parameter. Parameter is used to make it an extension method.
		public static bool IsFlagged<TEnumType>(this TEnumType value)
#pragma warning restore IDE0060 // Remove unused parameter.
			where TEnumType : struct, Enum
		{
			return Utils.IsFlaggedType<TEnumType>();
		}

		/// <summary>
		/// Removes the specified flags from the enum value.
		/// </summary>
		/// <typeparam name="TEnum">Enum type (must have FlagsAttribute).</typeparam>
		/// <param name="value">Enum value to modify.</param>
		/// <param name="flags">Flags to remove.</param>
		/// <returns>New enum value with the flags removed.</returns>
		/// <remarks>Multiple flags can be removed. Example: [<![CDATA[SomeVariable.RemoveFlags(MyFlags.B | MyFlags.C | MyFlags.D);]]> </remarks>
		/// <exception cref="ArgumentException">Thrown when T doesn't have the FlagsAttribute.</exception>
		public static TEnum RemoveFlags<TEnum>(this TEnum value, TEnum flags)
			where TEnum : struct, Enum
		{
			if (!Utils.IsFlaggedType<TEnum>())
				throw new ArgumentException($"Enum type {typeof(TEnum)} must have the FlagsAttribute.");

			ulong v = ToBits(value);
			ulong f = ToBits(flags);
			return (TEnum)Enum.ToObject(typeof(TEnum), v & ~f);
		}

		/// <summary>
		/// Toggles the specified flags on the enum value.
		/// </summary>
		/// <typeparam name="TEnum">Enum type (must have FlagsAttribute).</typeparam>
		/// <param name="value">Enum value to modify.</param>
		/// <param name="flags">Flags to toggle.</param>
		/// <returns>New enum value with the flags toggled.</returns>
		/// <exception cref="ArgumentException">Thrown when T doesn't have the FlagsAttribute.</exception>
		public static TEnum ToggleFlags<TEnum>(this TEnum value, TEnum flags)
			where TEnum : struct, Enum
		{
			if (!Utils.IsFlaggedType<TEnum>())
				throw new ArgumentException($"Enum type {typeof(TEnum)} must have the FlagsAttribute.");

			ulong v = ToBits(value);
			ulong f = ToBits(flags);
			return (TEnum)Enum.ToObject(typeof(TEnum), v ^ f);
		}

		/// <summary>
		/// Preserves signed enum bit patterns, including negative flags.
		/// </summary>
		private static ulong ToBits<TEnum>(TEnum value)
			where TEnum : struct, Enum
		{
			switch (Type.GetTypeCode(Enum.GetUnderlyingType(typeof(TEnum))))
			{
				case TypeCode.SByte:
				case TypeCode.Int16:
				case TypeCode.Int32:
				case TypeCode.Int64:
					return unchecked((ulong)Convert.ToInt64(value));
				default:
					return Convert.ToUInt64(value);
			}
		}

		#endregion
	}
}
