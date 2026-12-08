using System;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;

internal static class ReflectionHelpers
{
	[CompilerGenerated]
	private sealed class T0006<TObj, TVal>
	{
		public FieldInfo F0014;

		internal TVal M0026(TObj P_0)
		{
			return (TVal)F0014.GetValue(F0014.IsStatic ? null : ((object)P_0));
		}
	}

	[CompilerGenerated]
	private sealed class T0007<TObj, TVal>
	{
		public FieldInfo F0015;

		internal void M0027(TObj P_0, TVal P_1)
		{
			F0015.SetValue(F0015.IsStatic ? null : ((object)P_0), P_1);
		}
	}

	[CompilerGenerated]
	private sealed class T0008<TStruct, TVal> where TStruct : struct
	{
		public FieldInfo F0016;

		internal TVal M0028(ref TStruct P_0)
		{
			object obj = P_0;
			return (TVal)F0016.GetValue(obj);
		}
	}

	[CompilerGenerated]
	private sealed class T0009<TStruct, TVal> where TStruct : struct
	{
		public FieldInfo F0017;

		internal void M0029(ref TStruct P_0, TVal P_1)
		{
			object obj = P_0;
			F0017.SetValue(obj, P_1);
			P_0 = (TStruct)obj;
		}
	}

	[CompilerGenerated]
	private sealed class T0010<TVal>
	{
		public FieldInfo F0018;

		internal TVal M0030()
		{
			return (TVal)F0018.GetValue(null);
		}
	}

	[CompilerGenerated]
	private sealed class T0011<TVal>
	{
		public FieldInfo F0019;

		internal void M0031(TVal P_0)
		{
			F0019.SetValue(null, P_0);
		}
	}

	[CompilerGenerated]
	private sealed class T0012<TObj>
	{
		public MethodInfo F0020;

		internal void M0032(TObj P_0)
		{
			F0020.Invoke(P_0, null);
		}
	}

	[CompilerGenerated]
	private sealed class T0013<TObj, TArg>
	{
		public MethodInfo F0021;

		internal void M0033(TObj P_0, TArg P_1)
		{
			F0021.Invoke(P_0, new object[1] { P_1 });
		}
	}

	[CompilerGenerated]
	private sealed class T0014
	{
		public MethodInfo F0022;

		internal void M0034()
		{
			F0022.Invoke(null, null);
		}
	}

	public static Func<TObj, TVal> CreateFieldGetter<TObj, TVal>(FieldInfo P_0)
	{
		if (P_0 == null)
		{
			return null;
		}
		try
		{
			DynamicMethod dynamicMethod = new DynamicMethod("fr_g_" + P_0.Name, typeof(TVal), new Type[1] { typeof(TObj) }, P_0.DeclaringType ?? typeof(TObj), skipVisibility: true);
			ILGenerator iLGenerator = dynamicMethod.GetILGenerator();
			if (!P_0.IsStatic)
			{
				iLGenerator.Emit(OpCodes.Ldarg_0);
				if (P_0.DeclaringType != null && typeof(TObj) != P_0.DeclaringType)
				{
					iLGenerator.Emit(P_0.DeclaringType.IsValueType ? OpCodes.Unbox_Any : OpCodes.Castclass, P_0.DeclaringType);
				}
			}
			iLGenerator.Emit(P_0.IsStatic ? OpCodes.Ldsfld : OpCodes.Ldfld, P_0);
			if (P_0.FieldType.IsValueType && !typeof(TVal).IsValueType)
			{
				iLGenerator.Emit(OpCodes.Box, P_0.FieldType);
			}
			else if (typeof(TVal) != P_0.FieldType && !typeof(TVal).IsAssignableFrom(P_0.FieldType))
			{
				iLGenerator.Emit(OpCodes.Castclass, typeof(TVal));
			}
			iLGenerator.Emit(OpCodes.Ret);
			return (Func<TObj, TVal>)dynamicMethod.CreateDelegate(typeof(Func<TObj, TVal>));
		}
		catch
		{
			return (TObj val) => (TVal)P_0.GetValue(P_0.IsStatic ? null : ((object)val));
		}
	}

	public static Action<TObj, TVal> CreateFieldSetter<TObj, TVal>(FieldInfo P_0)
	{
		if (P_0 == null)
		{
			return null;
		}
		try
		{
			DynamicMethod dynamicMethod = new DynamicMethod("fr_s_" + P_0.Name, typeof(void), new Type[2]
			{
				typeof(TObj),
				typeof(TVal)
			}, P_0.DeclaringType ?? typeof(TObj), skipVisibility: true);
			ILGenerator iLGenerator = dynamicMethod.GetILGenerator();
			if (!P_0.IsStatic)
			{
				iLGenerator.Emit(OpCodes.Ldarg_0);
				if (P_0.DeclaringType != null && typeof(TObj) != P_0.DeclaringType)
				{
					iLGenerator.Emit(P_0.DeclaringType.IsValueType ? OpCodes.Unbox_Any : OpCodes.Castclass, P_0.DeclaringType);
				}
			}
			iLGenerator.Emit(OpCodes.Ldarg_1);
			if (P_0.FieldType != typeof(TVal))
			{
				if (!typeof(TVal).IsValueType && P_0.FieldType.IsValueType)
				{
					iLGenerator.Emit(OpCodes.Unbox_Any, P_0.FieldType);
				}
				else if (!P_0.FieldType.IsAssignableFrom(typeof(TVal)))
				{
					iLGenerator.Emit(OpCodes.Castclass, P_0.FieldType);
				}
			}
			iLGenerator.Emit(P_0.IsStatic ? OpCodes.Stsfld : OpCodes.Stfld, P_0);
			iLGenerator.Emit(OpCodes.Ret);
			return (Action<TObj, TVal>)dynamicMethod.CreateDelegate(typeof(Action<TObj, TVal>));
		}
		catch
		{
			return (TObj val, TVal val2) =>
			{
				P_0.SetValue(P_0.IsStatic ? null : ((object)val), val2);
			};
		}
	}

	public static global::StructFieldGetter<TStruct, TVal> CreateStructFieldGetter<TStruct, TVal>(FieldInfo P_0) where TStruct : struct
	{
		if (P_0 == null || P_0.IsStatic || P_0.DeclaringType != typeof(TStruct))
		{
			return null;
		}
		try
		{
			DynamicMethod dynamicMethod = new DynamicMethod("fr_rg_" + P_0.Name, typeof(TVal), new Type[1] { typeof(TStruct).MakeByRefType() }, typeof(TStruct), skipVisibility: true);
			ILGenerator iLGenerator = dynamicMethod.GetILGenerator();
			iLGenerator.Emit(OpCodes.Ldarg_0);
			iLGenerator.Emit(OpCodes.Ldfld, P_0);
			iLGenerator.Emit(OpCodes.Ret);
			return (global::StructFieldGetter<TStruct, TVal>)dynamicMethod.CreateDelegate(typeof(global::StructFieldGetter<TStruct, TVal>));
		}
		catch
		{
			return delegate(ref TStruct reference)
			{
				object obj2 = reference;
				return (TVal)P_0.GetValue(obj2);
			};
		}
	}

	public static global::StructFieldSetter<TStruct, TVal> CreateStructFieldSetter<TStruct, TVal>(FieldInfo P_0) where TStruct : struct
	{
		if (P_0 == null || P_0.IsStatic || P_0.DeclaringType != typeof(TStruct))
		{
			return null;
		}
		try
		{
			DynamicMethod dynamicMethod = new DynamicMethod("fr_rs_" + P_0.Name, typeof(void), new Type[2]
			{
				typeof(TStruct).MakeByRefType(),
				typeof(TVal)
			}, typeof(TStruct), skipVisibility: true);
			ILGenerator iLGenerator = dynamicMethod.GetILGenerator();
			iLGenerator.Emit(OpCodes.Ldarg_0);
			iLGenerator.Emit(OpCodes.Ldarg_1);
			iLGenerator.Emit(OpCodes.Stfld, P_0);
			iLGenerator.Emit(OpCodes.Ret);
			return (global::StructFieldSetter<TStruct, TVal>)dynamicMethod.CreateDelegate(typeof(global::StructFieldSetter<TStruct, TVal>));
		}
		catch
		{
			return delegate(ref TStruct reference, TVal val)
			{
				object obj2 = reference;
				P_0.SetValue(obj2, val);
				reference = (TStruct)obj2;
			};
		}
	}

	public static Func<TVal> CreateStaticFieldGetter<TVal>(FieldInfo P_0)
	{
		if (P_0 == null || !P_0.IsStatic)
		{
			return null;
		}
		try
		{
			DynamicMethod dynamicMethod = new DynamicMethod("fr_sg_" + P_0.Name, typeof(TVal), Type.EmptyTypes, P_0.DeclaringType, skipVisibility: true);
			ILGenerator iLGenerator = dynamicMethod.GetILGenerator();
			iLGenerator.Emit(OpCodes.Ldsfld, P_0);
			if (typeof(TVal) != P_0.FieldType && !typeof(TVal).IsAssignableFrom(P_0.FieldType))
			{
				iLGenerator.Emit(OpCodes.Castclass, typeof(TVal));
			}
			iLGenerator.Emit(OpCodes.Ret);
			return (Func<TVal>)dynamicMethod.CreateDelegate(typeof(Func<TVal>));
		}
		catch
		{
			return () => (TVal)P_0.GetValue(null);
		}
	}

	public static Action<TVal> CreateStaticFieldSetter<TVal>(FieldInfo P_0)
	{
		if (P_0 == null || !P_0.IsStatic)
		{
			return null;
		}
		try
		{
			DynamicMethod dynamicMethod = new DynamicMethod("fr_ss_" + P_0.Name, typeof(void), new Type[1] { typeof(TVal) }, P_0.DeclaringType, skipVisibility: true);
			ILGenerator iLGenerator = dynamicMethod.GetILGenerator();
			iLGenerator.Emit(OpCodes.Ldarg_0);
			iLGenerator.Emit(OpCodes.Stsfld, P_0);
			iLGenerator.Emit(OpCodes.Ret);
			return (Action<TVal>)dynamicMethod.CreateDelegate(typeof(Action<TVal>));
		}
		catch
		{
			return (TVal val) =>
			{
				P_0.SetValue(null, val);
			};
		}
	}

	public static Action<TObj> CreateInstanceMethodInvoker<TObj>(MethodInfo P_0)
	{
		if (P_0 == null || P_0.IsStatic)
		{
			return null;
		}
		try
		{
			return (Action<TObj>)Delegate.CreateDelegate(typeof(Action<TObj>), null, P_0);
		}
		catch
		{
			return (TObj val) =>
			{
				P_0.Invoke(val, null);
			};
		}
	}

	public static Action<TObj, TArg> CreateInstanceMethodInvoker1<TObj, TArg>(MethodInfo P_0)
	{
		if (P_0 == null || P_0.IsStatic)
		{
			return null;
		}
		try
		{
			return (Action<TObj, TArg>)Delegate.CreateDelegate(typeof(Action<TObj, TArg>), null, P_0);
		}
		catch
		{
			return (TObj val, TArg val2) =>
			{
				P_0.Invoke(val, new object[1] { val2 });
			};
		}
	}

	public static Action CreateStaticMethodInvoker(MethodInfo P_0)
	{
		if (P_0 == null || !P_0.IsStatic)
		{
			return null;
		}
		try
		{
			return (Action)Delegate.CreateDelegate(typeof(Action), P_0);
		}
		catch
		{
			return () =>
			{
				P_0.Invoke(null, null);
			};
		}
	}
}
