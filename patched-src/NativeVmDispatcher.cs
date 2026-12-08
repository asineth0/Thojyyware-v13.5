using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;

internal static class NativeVmDispatcher
{
	private static readonly object loadGate;

	private static readonly object resolveGate;

	private static readonly object prewarmGate;

	private static byte[] programBytes;

	private static GCHandle programPin;

	private static IntPtr programPtr;

	private static byte[] mvidBytes;

	private static GCHandle mvidPin;

	private static IntPtr mvidPtr;

	private static object[] resolverCache;

	private static int resolverSlotCount;

	private static int resolverTableOffset;

	private static int programBaseOffset;

	private static uint descriptorSeed;

	private static int[] entryDescriptorOffset;

	private static int[] entryDescriptorLength;

	private static ushort[] entryFlags;

	private static uint[] entryKey;

	private static byte[] entryPrewarmKind;

	private static byte[] entryDomain;

	private static bool[] domainPrewarmed;

	private static int entryIdSalt;

	private static uint stringLcgMul;

	private static uint stringLcgAdd;

	private static bool programLoaded;

	internal static uint M2735()
	{
		return 3782987596u;
	}

	internal static uint M2736()
	{
		return 3645802536u;
	}

	internal static uint M2737()
	{
		return 2008365089u;
	}

	internal static uint M2738()
	{
		return 2717837353u;
	}

	internal static uint M2739()
	{
		return 776439751u;
	}

	internal static uint M2740()
	{
		return 2819337951u;
	}

	internal static int GetEntryIdSalt()
	{
		return -307009099;
	}

	internal static string GetProgramResourceName()
	{
		return ".e5f6ea";
	}

	internal unsafe static bool PrewarmDomainThunk(byte P_0, IntPtr P_1, int[] P_2, uint[] P_3)
	{
		return ((delegate*<byte, IntPtr, int[], uint[], bool>)(&NativeSecurity.PrewarmVmDomain))(P_0, P_1, P_2, P_3);
	}

	internal static ulong VmExecuteBegin(int P_0, uint P_1, byte P_2, byte P_3, IntPtr P_4, IntPtr P_5, int P_6, int P_7, int P_8, IntPtr P_9, IntPtr P_10, int P_11, IntPtr P_12)
	{
		return NativeSecurity.VmExecuteBegin(P_0, P_1, P_2, P_3, P_4, P_5, P_6, P_7, P_8, P_9, P_10, P_11, P_12);
	}

	internal unsafe static int VmExecuteStep(ulong P_0, IntPtr P_1)
	{
		return ((delegate*<ulong, IntPtr, int>)(&NativeSecurity.VmExecuteStep))(P_0, P_1);
	}

	internal unsafe static void VmExecuteEnd(ulong P_0)
	{
		((delegate*<ulong, void>)(&NativeSecurity.VmExecuteEnd))(P_0);
	}

	internal unsafe static void WipeBufferThunk(byte[] P_0)
	{
		((delegate*<byte[], void>)(&NativeSecurity.ZeroMemory))(P_0);
	}

	private unsafe static void PrewarmWorker(object P_0)
	{
		try
		{
			((delegate*<byte, void>)(&PrewarmDomain))(1);
			((delegate*<byte, void>)(&PrewarmDomain))(2);
			((delegate*<byte, void>)(&PrewarmDomain))(3);
		}
		catch
		{
		}
	}

	internal unsafe static void StartVmPrewarm()
	{
		if (OfflineRuntime.Enabled)
		{
			return;
		}
		((delegate*<void>)(&LoadProgram))();
		((delegate*<byte, void>)(&PrewarmDomain))(0);
		ThreadPool.QueueUserWorkItem(PrewarmWorker);
	}

	private unsafe static void PrewarmDomain(byte domain)
	{
		if (domain >= 4 || (domainPrewarmed != null && domainPrewarmed[domain]))
		{
			return;
		}
		lock (prewarmGate)
		{
			if (domainPrewarmed[domain])
			{
				return;
			}
			int entryCount = 0;
			for (int i = 0; i < entryPrewarmKind.Length; i++)
			{
				if (entryPrewarmKind[i] == 1 && entryDomain[i] == domain)
				{
					entryCount++;
				}
			}
			if (entryCount > 0)
			{
				int[] entryIndices = new int[entryCount];
				uint[] entryKeys = new uint[entryCount];
				int entryIndex = 0;
				for (int j = 0; j < entryPrewarmKind.Length; j++)
				{
					if (entryPrewarmKind[j] == 1 && entryDomain[j] == domain)
					{
						entryIndices[entryIndex] = j;
						entryKeys[entryIndex] = entryKey[j];
						entryIndex++;
					}
				}
				if (!((delegate*<byte, IntPtr, int[], uint[], bool>)(&PrewarmDomainThunk))(domain, mvidPtr, entryIndices, entryKeys))
				{
					throw new InvalidProgramException();
				}
			}
			domainPrewarmed[domain] = true;
		}
	}

	private static int ReadInt32(byte[] P_0, ref int P_1)
	{
		int result = P_0[P_1] | (P_0[P_1 + 1] << 8) | (P_0[P_1 + 2] << 16) | (P_0[P_1 + 3] << 24);
		P_1 += 4;
		return result;
	}

	private static string ReadEncryptedString(byte[] P_0, ref int P_1, ref uint P_2)
	{
		int length = P_0[P_1] | (P_0[P_1 + 1] << 8);
		P_1 += 2;
		byte[] bytes = new byte[length];
		for (int byteIndex = 0; byteIndex < length; byteIndex++)
		{
			P_2 = P_2 * stringLcgMul + stringLcgAdd;
			bytes[byteIndex] = (byte)(P_0[P_1 + byteIndex] ^ (byte)(P_2 >> 24));
		}
		P_1 += length;
		return Encoding.UTF8.GetString(bytes);
	}

	private static string GetAssemblySimpleName(Assembly assembly)
	{
		if (assembly == null)
		{
			return string.Empty;
		}
		string fullName = assembly.FullName;
		if (string.IsNullOrEmpty(fullName))
		{
			return string.Empty;
		}
		int commaIndex = fullName.IndexOf(',');
		if (commaIndex <= 0)
		{
			return fullName.Trim();
		}
		return fullName.Substring(0, commaIndex).Trim();
	}

	private unsafe static Type ResolveType(string typeName, string assemblyName)
	{
		if (!string.IsNullOrEmpty(assemblyName))
		{
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			for (int i = 0; i < assemblies.Length; i++)
			{
				if (string.Equals(((delegate*<Assembly, string>)(&GetAssemblySimpleName))(assemblies[i]), assemblyName, StringComparison.OrdinalIgnoreCase))
				{
					Type type = assemblies[i].GetType(typeName, throwOnError: false);
					if (type != null)
					{
						return type;
					}
				}
			}
			Type type2 = Type.GetType(typeName + ", " + assemblyName, throwOnError: false);
			if (type2 != null)
			{
				return type2;
			}
		}
		return Type.GetType(typeName, throwOnError: true);
	}

	private unsafe static Type ReadTypeDescriptor(byte[] program, ref int offset, ref uint stringSeed, Type[] genericArgs)
	{
		switch (program[offset++])
		{
		default:
			throw new InvalidProgramException();
		case 1:
		{
			string text = ((delegate*<byte[], ref int, ref uint, string>)(&ReadEncryptedString))(program, ref offset, ref stringSeed);
			string text2 = ((delegate*<byte[], ref int, ref uint, string>)(&ReadEncryptedString))(program, ref offset, ref stringSeed);
			return ((delegate*<string, string, Type>)(&ResolveType))(text, text2);
		}
		case 4:
		{
			byte b2 = program[offset++];
			if (genericArgs == null || b2 >= genericArgs.Length)
			{
				return typeof(object);
			}
			return genericArgs[b2];
		}
		case 5:
			return ((delegate*<byte[], ref int, ref uint, Type[], Type>)(&ReadTypeDescriptor))(program, ref offset, ref stringSeed, genericArgs).MakeByRefType();
		case 3:
		{
			byte b3 = program[offset++];
			Type type2 = ((delegate*<byte[], ref int, ref uint, Type[], Type>)(&ReadTypeDescriptor))(program, ref offset, ref stringSeed, genericArgs);
			Type[] array = new Type[b3];
			for (int i = 0; i < b3; i++)
			{
				array[i] = ((delegate*<byte[], ref int, ref uint, Type[], Type>)(&ReadTypeDescriptor))(program, ref offset, ref stringSeed, genericArgs);
			}
			return type2.MakeGenericType(array);
		}
		case 2:
		{
			byte b = program[offset++];
			Type type = ((delegate*<byte[], ref int, ref uint, Type[], Type>)(&ReadTypeDescriptor))(program, ref offset, ref stringSeed, genericArgs);
			if (b > 1)
			{
				return type.MakeArrayType(b);
			}
			return type.MakeArrayType();
		}
		case 0:
		{
			int metadataToken = ((delegate*<byte[], ref int, int>)(&ReadInt32))(program, ref offset);
			return typeof(NativeVmDispatcher).Module.ResolveType(metadataToken);
		}
		}
	}

	private static bool ParametersMatch(ParameterInfo[] P_0, Type[] P_1)
	{
		if (P_0 != null && P_0.Length == P_1.Length)
		{
			int index = 0;
			while (true)
			{
				if (index >= P_0.Length)
				{
					return true;
				}
				if (P_0[index].ParameterType != P_1[index])
				{
					break;
				}
				index++;
			}
			return false;
		}
		return false;
	}

	private unsafe static ConstructorInfo FindConstructor(Type type, string name, Type[] paramTypes)
	{
		ConstructorInfo[] constructors;
		if (!(name == ".cctor"))
		{
			constructors = type.GetConstructors(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			foreach (ConstructorInfo constructorInfo in constructors)
			{
				if (!constructorInfo.IsStatic && ((delegate*<ParameterInfo[], Type[], bool>)(&ParametersMatch))(constructorInfo.GetParameters(), paramTypes))
				{
					return constructorInfo;
				}
			}
			return type.GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, paramTypes, null);
		}
		constructors = type.GetConstructors(BindingFlags.DeclaredOnly | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		foreach (ConstructorInfo constructorInfo2 in constructors)
		{
			if (constructorInfo2.IsStatic && ((delegate*<ParameterInfo[], Type[], bool>)(&ParametersMatch))(constructorInfo2.GetParameters(), paramTypes))
			{
				return constructorInfo2;
			}
		}
		return null;
	}

	private unsafe static MethodInfo FindMethod(Type P_0, string P_1, Type[] P_2)
	{
		MethodInfo[] methods = P_0.GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		foreach (MethodInfo methodInfo in methods)
		{
			if (string.Equals(methodInfo.Name, P_1, StringComparison.Ordinal) && !methodInfo.IsGenericMethodDefinition && ((delegate*<ParameterInfo[], Type[], bool>)(&ParametersMatch))(methodInfo.GetParameters(), P_2))
			{
				return methodInfo;
			}
		}
		methods = P_0.GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		foreach (MethodInfo methodInfo2 in methods)
		{
			if (string.Equals(methodInfo2.Name, P_1, StringComparison.Ordinal) && !methodInfo2.IsGenericMethodDefinition && ((delegate*<ParameterInfo[], Type[], bool>)(&ParametersMatch))(methodInfo2.GetParameters(), P_2))
			{
				return methodInfo2;
			}
		}
		return P_0.GetMethod(P_1, BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, P_2, null) ?? P_0.GetMethod(P_1, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, P_2, null);
	}

	private unsafe static object ResolveSlot(int slotIndex)
	{
		if (slotIndex < 0 || slotIndex >= resolverSlotCount)
		{
			throw new InvalidProgramException();
		}
		object obj = resolverCache[slotIndex];
		if (obj != null)
		{
			return obj;
		}
		lock (resolveGate)
		{
			obj = resolverCache[slotIndex];
			if (obj != null)
			{
				return obj;
			}
			int tableOffset = resolverTableOffset + slotIndex * 4;
			int descriptorOffset = programBytes[tableOffset] | (programBytes[tableOffset + 1] << 8) | (programBytes[tableOffset + 2] << 16) | (programBytes[tableOffset + 3] << 24);
			int cursor = programBaseOffset + descriptorOffset;
			uint seed = descriptorSeed ^ (uint)(slotIndex * (int)stringLcgMul) ^ stringLcgAdd;
			object result;
			switch (programBytes[cursor++])
			{
			case 0:
			{
				int methodToken = ((delegate*<byte[], ref int, int>)(&ReadInt32))(programBytes, ref cursor);
				result = typeof(NativeVmDispatcher).Module.ResolveMethod(methodToken);
				break;
			}
			case 1:
			{
				int fieldToken = ((delegate*<byte[], ref int, int>)(&ReadInt32))(programBytes, ref cursor);
				result = typeof(NativeVmDispatcher).Module.ResolveField(fieldToken);
				break;
			}
			case 2:
				result = ((delegate*<byte[], ref int, ref uint, Type[], Type>)(&ReadTypeDescriptor))(programBytes, ref cursor, ref seed, null);
				break;
			case 3:
			{
				Type declaringType = ((delegate*<byte[], ref int, ref uint, Type[], Type>)(&ReadTypeDescriptor))(programBytes, ref cursor, ref seed, null);
				Type[] genericArgs = (declaringType.IsGenericType ? declaringType.GetGenericArguments() : null);
				string methodName = ((delegate*<byte[], ref int, ref uint, string>)(&ReadEncryptedString))(programBytes, ref cursor, ref seed);
				int genericArgCount = programBytes[cursor++];
				Type[] paramTypes = new Type[genericArgCount];
				for (int argIndex = 0; argIndex < genericArgCount; argIndex++)
				{
					paramTypes[argIndex] = ((delegate*<byte[], ref int, ref uint, Type[], Type>)(&ReadTypeDescriptor))(programBytes, ref cursor, ref seed, genericArgs);
				}
				result = ((!(methodName == ".ctor") && !(methodName == ".cctor")) ? ((MethodBase)((delegate*<Type, string, Type[], MethodInfo>)(&FindMethod))(declaringType, methodName, paramTypes)) : ((MethodBase)((delegate*<Type, string, Type[], ConstructorInfo>)(&FindConstructor))(declaringType, methodName, paramTypes)));
				if (result == null)
				{
					throw new MissingMethodException(declaringType.FullName, methodName);
				}
				break;
			}
			case 4:
			{
				Type type = ((delegate*<byte[], ref int, ref uint, Type[], Type>)(&ReadTypeDescriptor))(programBytes, ref cursor, ref seed, null);
				string text = ((delegate*<byte[], ref int, ref uint, string>)(&ReadEncryptedString))(programBytes, ref cursor, ref seed);
				result = type.GetField(text, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
				if (result == null)
				{
					throw new MissingFieldException(type.FullName, text);
				}
				break;
			}
			default:
				throw new InvalidProgramException();
			}
			resolverCache[slotIndex] = result;
			return result;
		}
	}

	private static double DecodeScalar(byte typeTag, ulong raw)
	{
		return typeTag switch
		{
			4 => BitConverter.Int64BitsToDouble((long)raw), 
			2 => (long)raw, 
			_ => (int)raw, 
		};
	}

	private unsafe static object DecodeValue(byte P_0, ulong P_1, object[] P_2, Type P_3)
	{
		if (P_3.IsByRef)
		{
			P_3 = P_3.GetElementType();
		}
		if (P_3 == typeof(object))
		{
			switch (P_0)
			{
			case 0:
				return null;
			case 1:
				return (int)P_1;
			case 2:
				return (long)P_1;
			case 4:
				return BitConverter.Int64BitsToDouble((long)P_1);
			default:
			{
				int num = (int)P_1;
				if (P_2 == null || num < 0 || num >= P_2.Length)
				{
					return null;
				}
				return P_2[num];
			}
			}
		}
		if (P_3 == typeof(bool))
		{
			return (P_0 == 4) ? (((delegate*<byte, ulong, double>)(&DecodeScalar))(P_0, P_1) != 0.0) : ((int)P_1 != 0);
		}
		if (P_3 == typeof(byte))
		{
			return (byte)(P_1 & 0xFFL);
		}
		if (P_3 == typeof(sbyte))
		{
			return (sbyte)(P_1 & 0xFFL);
		}
		if (P_3 == typeof(short))
		{
			return (short)(P_1 & 0xFFFFL);
		}
		if (P_3 == typeof(ushort))
		{
			return (ushort)(P_1 & 0xFFFFL);
		}
		if (P_3 == typeof(char))
		{
			return (char)(P_1 & 0xFFFFL);
		}
		if (P_3 == typeof(int))
		{
			return (int)P_1;
		}
		if (P_3 == typeof(uint))
		{
			return (uint)P_1;
		}
		if (P_3 == typeof(long))
		{
			return (long)P_1;
		}
		if (P_3 == typeof(ulong))
		{
			return P_1;
		}
		if (P_3 == typeof(float))
		{
			switch (P_0)
			{
			case 4:
				return (float)BitConverter.Int64BitsToDouble((long)P_1);
			case 3:
			{
				int num2 = (int)P_1;
				if (((P_2 != null && num2 >= 0 && num2 < P_2.Length) ? P_2[num2] : null) is float num3)
				{
					return num3;
				}
				break;
			}
			}
			return (float)((delegate*<byte, ulong, double>)(&DecodeScalar))(P_0, P_1);
		}
		if (P_3 == typeof(double))
		{
			switch (P_0)
			{
			case 4:
				return BitConverter.Int64BitsToDouble((long)P_1);
			case 3:
			{
				int num4 = (int)P_1;
				if (((P_2 != null && num4 >= 0 && num4 < P_2.Length) ? P_2[num4] : null) is double num5)
				{
					return num5;
				}
				break;
			}
			}
			return ((delegate*<byte, ulong, double>)(&DecodeScalar))(P_0, P_1);
		}
		if (P_3.IsEnum)
		{
			Type underlyingType = Enum.GetUnderlyingType(P_3);
			if (underlyingType == typeof(ulong))
			{
				return Enum.ToObject(P_3, P_1);
			}
			if (underlyingType == typeof(long))
			{
				return Enum.ToObject(P_3, (long)P_1);
			}
			if (underlyingType == typeof(uint))
			{
				return Enum.ToObject(P_3, (uint)P_1);
			}
			if (underlyingType == typeof(byte))
			{
				return Enum.ToObject(P_3, (byte)(P_1 & 0xFFL));
			}
			if (underlyingType == typeof(sbyte))
			{
				return Enum.ToObject(P_3, (sbyte)(P_1 & 0xFFL));
			}
			if (underlyingType == typeof(short))
			{
				return Enum.ToObject(P_3, (short)(P_1 & 0xFFFFL));
			}
			if (underlyingType == typeof(ushort))
			{
				return Enum.ToObject(P_3, (ushort)(P_1 & 0xFFFFL));
			}
			return Enum.ToObject(P_3, (int)P_1);
		}
		switch (P_0)
		{
		case 0:
			return null;
		case 1:
			if (P_3.IsValueType)
			{
				return (int)P_1;
			}
			break;
		}
		if (P_0 == 2 && P_3.IsValueType)
		{
			return (long)P_1;
		}
		if (P_0 == 4 && P_3.IsValueType)
		{
			return BitConverter.Int64BitsToDouble((long)P_1);
		}
		if (P_0 == 3)
		{
			int num6 = (int)P_1;
			if (P_2 == null || num6 < 0 || num6 >= P_2.Length)
			{
				return null;
			}
			return P_2[num6];
		}
		return null;
	}

	private static void EncodeValue(object value, Type type, ref object[] objectPool, ref int objectCount, out byte typeTags, out ulong values)
	{
		if (value != null)
		{
			if (!type.IsEnum)
			{
				if (type == typeof(bool))
				{
					typeTags = 1;
					values = (ulong)(((bool)value) ? 1 : 0);
				}
				else if (type == typeof(byte))
				{
					typeTags = 1;
					values = (byte)value;
				}
				else if (type == typeof(sbyte))
				{
					typeTags = 1;
					values = (ulong)(sbyte)value;
				}
				else if (!(type == typeof(short)))
				{
					if (!(type == typeof(ushort)))
					{
						if (type == typeof(char))
						{
							typeTags = 1;
							values = (char)value;
						}
						else if (!(type == typeof(int)))
						{
							if (!(type == typeof(uint)))
							{
								if (type == typeof(long))
								{
									typeTags = 2;
									values = (ulong)(long)value;
								}
								else if (!(type == typeof(ulong)))
								{
									if (!(type == typeof(float)))
									{
										if (type == typeof(double))
										{
											typeTags = 4;
											values = (ulong)BitConverter.DoubleToInt64Bits((double)value);
											return;
										}
										if (objectCount >= objectPool.Length)
										{
											Array.Resize(ref objectPool, objectPool.Length * 2);
										}
										int objectIndex = objectCount++;
										objectPool[objectIndex] = value;
										typeTags = 3;
										values = (ulong)objectIndex;
									}
									else
									{
										typeTags = 4;
										values = (ulong)BitConverter.DoubleToInt64Bits((float)value);
									}
								}
								else
								{
									typeTags = 2;
									values = (ulong)value;
								}
							}
							else
							{
								typeTags = 1;
								values = (ulong)(int)(uint)value;
							}
						}
						else
						{
							typeTags = 1;
							values = (ulong)(int)value;
						}
					}
					else
					{
						typeTags = 1;
						values = (ushort)value;
					}
				}
				else
				{
					typeTags = 1;
					values = (ulong)(short)value;
				}
			}
			else
			{
				Type underlyingType = Enum.GetUnderlyingType(type);
				if (underlyingType == typeof(long) || underlyingType == typeof(ulong))
				{
					typeTags = 2;
					values = Convert.ToUInt64(value);
				}
				else
				{
					typeTags = 1;
					values = (ulong)Convert.ToInt32(value);
				}
			}
		}
		else
		{
			typeTags = 0;
			values = 0uL;
		}
	}

	private static void WriteInt32(byte[] buffer, int offset, uint value)
	{
		buffer[offset] = (byte)(value & 0xFF);
		buffer[offset + 1] = (byte)((value >> 8) & 0xFF);
		buffer[offset + 2] = (byte)((value >> 16) & 0xFF);
		buffer[offset + 3] = (byte)((value >> 24) & 0xFF);
	}

	private unsafe static void LoadProgram()
	{
		if (programLoaded)
		{
			return;
		}
		lock (loadGate)
		{
			if (programLoaded)
			{
				return;
			}
			entryIdSalt = ((delegate*<int>)(&GetEntryIdSalt))();
			stringLcgMul = ((delegate*<uint>)(&M2739))();
			stringLcgAdd = ((delegate*<uint>)(&M2740))();
			mvidBytes = typeof(NativeVmDispatcher).Assembly.ManifestModule.ModuleVersionId.ToByteArray();
			mvidPin = GCHandle.Alloc(mvidBytes, GCHandleType.Pinned);
			mvidPtr = mvidPin.AddrOfPinnedObject();
			using (Stream stream = typeof(NativeVmDispatcher).Assembly.GetManifestResourceStream(((delegate*<string>)(&GetProgramResourceName))()))
			{
				if (stream == null || stream.Length < 68L)
				{
					throw new InvalidProgramException();
				}
				byte[] array = new byte[stream.Length];
				int i;
				int num;
				for (i = 0; i < array.Length; i += num)
				{
					num = stream.Read(array, i, array.Length - i);
					if (num <= 0)
					{
						break;
					}
				}
				if (i != array.Length)
				{
					throw new InvalidProgramException();
				}
				byte[] array2 = new byte[32];
				((delegate*<byte[], int, uint, void>)(&WriteInt32))(array2, 0, ((delegate*<uint>)(&M2735))());
				((delegate*<byte[], int, uint, void>)(&WriteInt32))(array2, 4, ((delegate*<uint>)(&M2736))());
				((delegate*<byte[], int, uint, void>)(&WriteInt32))(array2, 8, ((delegate*<uint>)(&M2737))());
				((delegate*<byte[], int, uint, void>)(&WriteInt32))(array2, 12, ((delegate*<uint>)(&M2738))());
				Buffer.BlockCopy(mvidBytes, 0, array2, 16, 16);
				byte[] array3 = new byte[50];
				Buffer.BlockCopy(array2, 0, array3, 0, 32);
				Buffer.BlockCopy(array, 0, array3, 32, 16);
				int num2 = array.Length - 48;
				byte[] array4 = new byte[num2];
				byte[] array5 = null;
				byte[] array6 = null;
				try
				{
					using SHA256 sHA = SHA256.Create();
					array3[48] = 69;
					array3[49] = 52;
					array5 = sHA.ComputeHash(array3);
					array3[48] = 77;
					array3[49] = 52;
					array6 = sHA.ComputeHash(array3);
					byte[] array7 = new byte[16 + num2];
					Buffer.BlockCopy(array, 0, array7, 0, 16);
					Buffer.BlockCopy(array, 48, array7, 16, num2);
					byte[] array8;
					using (HMACSHA256 hMACSHA = new HMACSHA256(array6))
					{
						array8 = hMACSHA.ComputeHash(array7);
					}
					Array.Clear(array7, 0, array7.Length);
					int num3 = 0;
					for (int j = 0; j < 32; j++)
					{
						num3 |= array8[j] ^ array[16 + j];
					}
					Array.Clear(array8, 0, array8.Length);
					if (num3 != 0)
					{
						throw new InvalidProgramException();
					}
					byte[] array9 = new byte[36];
					Buffer.BlockCopy(array5, 0, array9, 0, 32);
					int num4 = 0;
					for (int k = 0; k < num2; k += 32)
					{
						((delegate*<byte[], int, uint, void>)(&WriteInt32))(array9, 32, (uint)num4);
						byte[] array10 = sHA.ComputeHash(array9);
						int num5 = num2 - k;
						if (num5 > 32)
						{
							num5 = 32;
						}
						for (int l = 0; l < num5; l++)
						{
							array4[k + l] = (byte)(array[48 + k + l] ^ array10[l]);
						}
						Array.Clear(array10, 0, array10.Length);
						num4++;
					}
					Array.Clear(array9, 0, array9.Length);
				}
				finally
				{
					Array.Clear(array2, 0, array2.Length);
					Array.Clear(array3, 0, array3.Length);
					Array.Clear(array, 0, array.Length);
					if (array5 != null)
					{
						Array.Clear(array5, 0, array5.Length);
					}
					if (array6 != null)
					{
						Array.Clear(array6, 0, array6.Length);
					}
				}
				int num6 = 0;
				descriptorSeed = (uint)((delegate*<byte[], ref int, int>)(&ReadInt32))(array4, ref num6);
				resolverTableOffset = ((delegate*<byte[], ref int, int>)(&ReadInt32))(array4, ref num6);
				programBaseOffset = ((delegate*<byte[], ref int, int>)(&ReadInt32))(array4, ref num6);
				resolverSlotCount = ((delegate*<byte[], ref int, int>)(&ReadInt32))(array4, ref num6);
				resolverCache = new object[(resolverSlotCount <= 0) ? 1 : resolverSlotCount];
				int num7 = ((delegate*<byte[], ref int, int>)(&ReadInt32))(array4, ref num6);
				entryDescriptorOffset = new int[num7];
				entryDescriptorLength = new int[num7];
				entryFlags = new ushort[num7];
				entryKey = new uint[num7];
				entryPrewarmKind = new byte[num7];
				entryDomain = new byte[num7];
				domainPrewarmed = new bool[4];
				for (int m = 0; m < num7; m++)
				{
					entryDescriptorOffset[m] = ((delegate*<byte[], ref int, int>)(&ReadInt32))(array4, ref num6);
					entryDescriptorLength[m] = ((delegate*<byte[], ref int, int>)(&ReadInt32))(array4, ref num6);
					entryFlags[m] = (ushort)(array4[num6] | (array4[num6 + 1] << 8));
					num6 += 2;
					entryKey[m] = (uint)((delegate*<byte[], ref int, int>)(&ReadInt32))(array4, ref num6);
					entryPrewarmKind[m] = array4[num6++];
					entryDomain[m] = array4[num6++];
				}
				programBytes = array4;
				programPin = GCHandle.Alloc(programBytes, GCHandleType.Pinned);
				programPtr = programPin.AddrOfPinnedObject();
			}
			programLoaded = true;
		}
	}

	public unsafe static object InvokeEntry(int entryId, object[] args, RuntimeTypeHandle returnType)
	{
		if (OfflineRuntime.Enabled)
		{
			Type rt = Type.GetTypeFromHandle(returnType);
			if (rt == typeof(void)) return null;
			if (rt == typeof(bool)) return true;
			if (rt == typeof(ulong)) return 1UL;
			if (rt == typeof(int)) return 1;
			return rt.IsValueType ? Activator.CreateInstance(rt) : null;
		}
		((delegate*<void>)(&LoadProgram))();
		int slotIndex = entryId ^ entryIdSalt;
		if (slotIndex < 0 || slotIndex >= entryDescriptorOffset.Length)
		{
			throw new InvalidProgramException();
		}
		int descriptorOffset = entryDescriptorOffset[slotIndex];
		int descriptorLength = entryDescriptorLength[slotIndex];
		int flags = entryFlags[slotIndex];
		uint key = entryKey[slotIndex];
		byte prewarmKind = entryPrewarmKind[slotIndex];
		byte domainIndex = entryDomain[slotIndex];
		if (prewarmKind == 1)
		{
			((delegate*<byte, void>)(&PrewarmDomain))(domainIndex);
		}
		object[] objectPool = new object[64];
		int objectCount = 0;
		int argCount = args?.Length ?? 0;
		if (argCount > 12)
		{
			throw new InvalidProgramException();
		}
		byte[] argTypeTags = new byte[12];
		ulong[] argValues = new ulong[12];
		for (int argIndex = 0; argIndex < argCount; argIndex++)
		{
			object arg = args[argIndex];
			if (arg == null)
			{
				argTypeTags[argIndex] = 0;
				argValues[argIndex] = 0uL;
			}
			else
			{
				((delegate*<object, Type, ref object[], ref int, ref byte, ref ulong, void>)(delegate*<object, Type, ref object[], ref int, out byte, out ulong, void>)(&EncodeValue))(arg, arg.GetType(), ref objectPool, ref objectCount, ref argTypeTags[argIndex], ref argValues[argIndex]);
			}
		}
		byte[] vmFrame = new byte[1160];
		GCHandle typeTagsPin = default;
		GCHandle valuesPin = default;
		GCHandle framePin = default;
		ulong vmHandle = 0uL;
		try
		{
			typeTagsPin = GCHandle.Alloc(argTypeTags, GCHandleType.Pinned);
			valuesPin = GCHandle.Alloc(argValues, GCHandleType.Pinned);
			framePin = GCHandle.Alloc(vmFrame, GCHandleType.Pinned);
			IntPtr vmFramePtr = framePin.AddrOfPinnedObject();
			vmHandle = VmExecuteBegin(slotIndex, key, domainIndex, prewarmKind, mvidPtr, programPtr, descriptorOffset, descriptorLength, flags, typeTagsPin.AddrOfPinnedObject(), valuesPin.AddrOfPinnedObject(), argCount, vmFramePtr);
			if (vmHandle == 0L)
			{
				throw new InvalidProgramException();
			}
			do
			{
				int requestKind = Marshal.ReadInt32(vmFramePtr, 0);
				if (requestKind == 1)
				{
					return null;
				}
				if (requestKind == 2)
				{
					byte returnTypeTag = Marshal.ReadByte(vmFramePtr, 124);
					ulong returnRaw = (ulong)Marshal.ReadInt64(vmFramePtr, 128);
					Type returnTypeInstance = Type.GetTypeFromHandle(returnType);
					return (returnTypeInstance == typeof(void)) ? null : ((delegate*<byte, ulong, object[], Type, object>)(&DecodeValue))(returnTypeTag, returnRaw, objectPool, returnTypeInstance);
				}
				if (requestKind < 0)
				{
					throw new InvalidProgramException();
				}
				int operand0 = Marshal.ReadInt32(vmFramePtr, 4);
				int operand2 = Marshal.ReadInt32(vmFramePtr, 12);
				byte resultTag = byte.MaxValue;
				ulong resultRaw = 0uL;
				switch (requestKind)
				{
				case 6:
				{
					byte[] array8 = new byte[operand0];
					if (operand0 > 0)
					{
						Marshal.Copy(IntPtr.Add(vmFramePtr, 136), array8, 0, operand0);
					}
					((delegate*<object, Type, ref object[], ref int, ref byte, ref ulong, void>)(delegate*<object, Type, ref object[], ref int, out byte, out ulong, void>)(&EncodeValue))(Encoding.UTF8.GetString(array8, 0, operand0), typeof(string), ref objectPool, ref objectCount, ref resultTag, ref resultRaw);
					break;
				}
				case 48:
				case 67:
				case 68:
				{
					object objA = ((delegate*<byte, ulong, object[], Type, object>)(&DecodeValue))(Marshal.ReadByte(vmFramePtr, 16), (ulong)Marshal.ReadInt64(vmFramePtr, 28), objectPool, typeof(object));
					object objB = ((delegate*<byte, ulong, object[], Type, object>)(&DecodeValue))(Marshal.ReadByte(vmFramePtr, 17), (ulong)Marshal.ReadInt64(vmFramePtr, 36), objectPool, typeof(object));
					bool flag = object.Equals(objA, objB);
					resultTag = 1;
					resultRaw = (ulong)((requestKind == 68) ? ((!flag) ? 1 : 0) : (flag ? 1 : 0));
					break;
				}
				case 80:
				{
					Array array6 = (Array)((delegate*<byte, ulong, object[], Type, object>)(&DecodeValue))(Marshal.ReadByte(vmFramePtr, 16), (ulong)Marshal.ReadInt64(vmFramePtr, 28), objectPool, typeof(Array));
					resultTag = 1;
					resultRaw = (ulong)array6.Length;
					break;
				}
				case 81:
				case 82:
				case 83:
				case 88:
				case 89:
				case 90:
				{
					int elementIndex = Marshal.ReadInt32(vmFramePtr, 36);
					object obj3 = ((delegate*<byte, ulong, object[], Type, object>)(&DecodeValue))(Marshal.ReadByte(vmFramePtr, 16), (ulong)Marshal.ReadInt64(vmFramePtr, 28), objectPool, typeof(Array));
					switch (requestKind)
					{
					case 81:
						resultTag = 1;
						resultRaw = ((byte[])obj3)[elementIndex];
						break;
					case 82:
					{
						object value2 = ((Array)obj3).GetValue(elementIndex);
						resultTag = 1;
						resultRaw = (ulong)(int)((value2 is uint num17) ? num17 : ((uint)Convert.ToInt32(value2)));
						break;
					}
					case 88:
						resultTag = 4;
						resultRaw = (ulong)BitConverter.DoubleToInt64Bits(((float[])obj3)[elementIndex]);
						break;
					case 89:
						resultTag = 4;
						resultRaw = (ulong)BitConverter.DoubleToInt64Bits(((double[])obj3)[elementIndex]);
						break;
					case 90:
					{
						object value = ((Array)obj3).GetValue(elementIndex);
						resultTag = 2;
						resultRaw = ((value is ulong num16) ? num16 : ((ulong)Convert.ToInt64(value)));
						break;
					}
					default:
						((delegate*<object, Type, ref object[], ref int, ref byte, ref ulong, void>)(delegate*<object, Type, ref object[], ref int, out byte, out ulong, void>)(&EncodeValue))(((Array)obj3).GetValue(elementIndex), typeof(object), ref objectPool, ref objectCount, ref resultTag, ref resultRaw);
						break;
					}
					break;
				}
				case 84:
				case 85:
				case 86:
				case 91:
				case 92:
				case 93:
				{
					int elementIndex2 = Marshal.ReadInt32(vmFramePtr, 36);
					object obj10 = ((delegate*<byte, ulong, object[], Type, object>)(&DecodeValue))(Marshal.ReadByte(vmFramePtr, 16), (ulong)Marshal.ReadInt64(vmFramePtr, 28), objectPool, typeof(Array));
					byte b4 = Marshal.ReadByte(vmFramePtr, 18);
					ulong rawValue = (ulong)Marshal.ReadInt64(vmFramePtr, 44);
					switch (requestKind)
					{
					case 84:
						((byte[])obj10)[elementIndex2] = (byte)(rawValue & 0xFFL);
						break;
					case 85:
					{
						Array array10 = (Array)obj10;
						Type elementType3 = array10.GetType().GetElementType();
						array10.SetValue((elementType3 == typeof(uint)) ? ((object)(uint)rawValue) : ((object)(int)rawValue), elementIndex2);
						break;
					}
					case 91:
						((float[])obj10)[elementIndex2] = (float)((delegate*<byte, ulong, double>)(&DecodeScalar))(b4, rawValue);
						break;
					case 92:
						((double[])obj10)[elementIndex2] = ((delegate*<byte, ulong, double>)(&DecodeScalar))(b4, rawValue);
						break;
					case 93:
					{
						Array array9 = (Array)obj10;
						Type elementType2 = array9.GetType().GetElementType();
						array9.SetValue((elementType2 == typeof(ulong)) ? ((object)rawValue) : ((object)(long)rawValue), elementIndex2);
						break;
					}
					default:
						((Array)obj10).SetValue(((delegate*<byte, ulong, object[], Type, object>)(&DecodeValue))(b4, rawValue, objectPool, typeof(object)), elementIndex2);
						break;
					}
					break;
				}
				case 87:
				{
					Type elementType = (Type)((delegate*<int, object>)(&ResolveSlot))(operand0);
					int length = Marshal.ReadInt32(vmFramePtr, 28);
					((delegate*<object, Type, ref object[], ref int, ref byte, ref ulong, void>)(delegate*<object, Type, ref object[], ref int, out byte, out ulong, void>)(&EncodeValue))(Array.CreateInstance(elementType, length), typeof(Array), ref objectPool, ref objectCount, ref resultTag, ref resultRaw);
					break;
				}
				case 96:
				{
					FieldInfo fieldInfo = (FieldInfo)((delegate*<int, object>)(&ResolveSlot))(operand0);
					((delegate*<object, Type, ref object[], ref int, ref byte, ref ulong, void>)(delegate*<object, Type, ref object[], ref int, out byte, out ulong, void>)(&EncodeValue))(fieldInfo.GetValue(null), fieldInfo.FieldType, ref objectPool, ref objectCount, ref resultTag, ref resultRaw);
					break;
				}
				case 97:
				{
					FieldInfo fieldInfo4 = (FieldInfo)((delegate*<int, object>)(&ResolveSlot))(operand0);
					object value4 = ((delegate*<byte, ulong, object[], Type, object>)(&DecodeValue))(Marshal.ReadByte(vmFramePtr, 16), (ulong)Marshal.ReadInt64(vmFramePtr, 28), objectPool, fieldInfo4.FieldType);
					fieldInfo4.SetValue(null, value4);
					break;
				}
				case 98:
				{
					MethodBase methodBase = (MethodBase)((delegate*<int, object>)(&ResolveSlot))(operand0);
					ParameterInfo[] parameters2 = methodBase.GetParameters();
					int num18 = parameters2.Length + ((!methodBase.IsStatic) ? 1 : 0);
					if (num18 > operand2)
					{
						throw new InvalidProgramException();
					}
					int num19 = operand2 - num18;
					object obj7 = (methodBase.IsStatic ? null : ((delegate*<byte, ulong, object[], Type, object>)(&DecodeValue))(Marshal.ReadByte(vmFramePtr, 16 + num19), (ulong)Marshal.ReadInt64(vmFramePtr, 28 + num19 * 8), objectPool, methodBase.DeclaringType));
					object[] array7 = new object[parameters2.Length];
					int num20 = num19 + ((!methodBase.IsStatic) ? 1 : 0);
					for (int k = 0; k < parameters2.Length; k++)
					{
						array7[k] = ((delegate*<byte, ulong, object[], Type, object>)(&DecodeValue))(Marshal.ReadByte(vmFramePtr, 16 + num20 + k), (ulong)Marshal.ReadInt64(vmFramePtr, 28 + (num20 + k) * 8), objectPool, parameters2[k].ParameterType);
					}
					Marshal.WriteInt32(vmFramePtr, 8, num18);
					object obj8 = methodBase.Invoke(obj7, array7);
					if (methodBase is MethodInfo methodInfo && methodInfo.ReturnType != typeof(void))
					{
						((delegate*<object, Type, ref object[], ref int, ref byte, ref ulong, void>)(delegate*<object, Type, ref object[], ref int, out byte, out ulong, void>)(&EncodeValue))(obj8, methodInfo.ReturnType, ref objectPool, ref objectCount, ref resultTag, ref resultRaw);
					}
					break;
				}
				case 99:
				{
					Type type3 = (Type)((delegate*<int, object>)(&ResolveSlot))(operand0);
					((delegate*<object, Type, ref object[], ref int, ref byte, ref ulong, void>)(delegate*<object, Type, ref object[], ref int, out byte, out ulong, void>)(&EncodeValue))(((delegate*<byte, ulong, object[], Type, object>)(&DecodeValue))(Marshal.ReadByte(vmFramePtr, 16), (ulong)Marshal.ReadInt64(vmFramePtr, 28), objectPool, type3), typeof(object), ref objectPool, ref objectCount, ref resultTag, ref resultRaw);
					break;
				}
				case 100:
				{
					FieldInfo fieldInfo3 = (FieldInfo)((delegate*<int, object>)(&ResolveSlot))(operand0);
					object obj5 = ((delegate*<byte, ulong, object[], Type, object>)(&DecodeValue))(Marshal.ReadByte(vmFramePtr, 16), (ulong)Marshal.ReadInt64(vmFramePtr, 28), objectPool, typeof(object));
					((delegate*<object, Type, ref object[], ref int, ref byte, ref ulong, void>)(delegate*<object, Type, ref object[], ref int, out byte, out ulong, void>)(&EncodeValue))(fieldInfo3.GetValue(obj5), fieldInfo3.FieldType, ref objectPool, ref objectCount, ref resultTag, ref resultRaw);
					break;
				}
				case 101:
				{
					FieldInfo fieldInfo2 = (FieldInfo)((delegate*<int, object>)(&ResolveSlot))(operand0);
					object obj4 = ((delegate*<byte, ulong, object[], Type, object>)(&DecodeValue))(Marshal.ReadByte(vmFramePtr, 16), (ulong)Marshal.ReadInt64(vmFramePtr, 28), objectPool, typeof(object));
					object value3 = ((delegate*<byte, ulong, object[], Type, object>)(&DecodeValue))(Marshal.ReadByte(vmFramePtr, 17), (ulong)Marshal.ReadInt64(vmFramePtr, 36), objectPool, fieldInfo2.FieldType);
					fieldInfo2.SetValue(obj4, value3);
					break;
				}
				case 102:
				{
					ConstructorInfo constructorInfo = (ConstructorInfo)((delegate*<int, object>)(&ResolveSlot))(operand0);
					ParameterInfo[] parameters = constructorInfo.GetParameters();
					int num13 = parameters.Length;
					if (num13 > operand2)
					{
						throw new InvalidProgramException();
					}
					int num14 = operand2 - num13;
					object[] array5 = new object[num13];
					for (int j = 0; j < num13; j++)
					{
						array5[j] = ((delegate*<byte, ulong, object[], Type, object>)(&DecodeValue))(Marshal.ReadByte(vmFramePtr, 16 + num14 + j), (ulong)Marshal.ReadInt64(vmFramePtr, 28 + (num14 + j) * 8), objectPool, parameters[j].ParameterType);
					}
					Marshal.WriteInt32(vmFramePtr, 8, num13);
					((delegate*<object, Type, ref object[], ref int, ref byte, ref ulong, void>)(delegate*<object, Type, ref object[], ref int, out byte, out ulong, void>)(&EncodeValue))(constructorInfo.Invoke(array5), constructorInfo.DeclaringType, ref objectPool, ref objectCount, ref resultTag, ref resultRaw);
					break;
				}
				case 103:
				{
					Type type4 = (Type)((delegate*<int, object>)(&ResolveSlot))(operand0);
					object obj9 = ((delegate*<byte, ulong, object[], Type, object>)(&DecodeValue))(Marshal.ReadByte(vmFramePtr, 16), (ulong)Marshal.ReadInt64(vmFramePtr, 28), objectPool, typeof(object));
					if (obj9 != null && !type4.IsInstanceOfType(obj9))
					{
						throw new InvalidCastException();
					}
					((delegate*<object, Type, ref object[], ref int, ref byte, ref ulong, void>)(delegate*<object, Type, ref object[], ref int, out byte, out ulong, void>)(&EncodeValue))(obj9, typeof(object), ref objectPool, ref objectCount, ref resultTag, ref resultRaw);
					break;
				}
				case 104:
				{
					Type type2 = (Type)((delegate*<int, object>)(&ResolveSlot))(operand0);
					object obj6 = ((delegate*<byte, ulong, object[], Type, object>)(&DecodeValue))(Marshal.ReadByte(vmFramePtr, 16), (ulong)Marshal.ReadInt64(vmFramePtr, 28), objectPool, typeof(object));
					if (obj6 != null && type2.IsInstanceOfType(obj6))
					{
						((delegate*<object, Type, ref object[], ref int, ref byte, ref ulong, void>)(delegate*<object, Type, ref object[], ref int, out byte, out ulong, void>)(&EncodeValue))(obj6, typeof(object), ref objectPool, ref objectCount, ref resultTag, ref resultRaw);
						break;
					}
					resultTag = 0;
					resultRaw = 0uL;
					break;
				}
				case 105:
				{
					Type type = (Type)((delegate*<int, object>)(&ResolveSlot))(operand0);
					object obj2 = ((delegate*<byte, ulong, object[], Type, object>)(&DecodeValue))(Marshal.ReadByte(vmFramePtr, 16), (ulong)Marshal.ReadInt64(vmFramePtr, 28), objectPool, typeof(object));
					if (type.IsValueType)
					{
						if (obj2 == null)
						{
							throw new NullReferenceException();
						}
						((delegate*<object, Type, ref object[], ref int, ref byte, ref ulong, void>)(delegate*<object, Type, ref object[], ref int, out byte, out ulong, void>)(&EncodeValue))(obj2, type, ref objectPool, ref objectCount, ref resultTag, ref resultRaw);
					}
					else
					{
						if (obj2 != null && !type.IsInstanceOfType(obj2))
						{
							throw new InvalidCastException();
						}
						((delegate*<object, Type, ref object[], ref int, ref byte, ref ulong, void>)(delegate*<object, Type, ref object[], ref int, out byte, out ulong, void>)(&EncodeValue))(obj2, typeof(object), ref objectPool, ref objectCount, ref resultTag, ref resultRaw);
					}
					break;
				}
				default:
					throw new InvalidProgramException();
				}
				Marshal.WriteByte(vmFramePtr, 124, resultTag);
				Marshal.WriteInt64(vmFramePtr, 128, (long)resultRaw);
			}
			while (((delegate*<ulong, IntPtr, int>)(&VmExecuteStep))(vmHandle, vmFramePtr) >= 0);
			throw new InvalidProgramException();
		}
		finally
		{
			if (vmHandle != 0L)
			{
				((delegate*<ulong, void>)(&VmExecuteEnd))(vmHandle);
			}
			((delegate*<byte[], void>)(&WipeBufferThunk))(vmFrame);
			if (framePin.IsAllocated)
			{
				framePin.Free();
			}
			if (valuesPin.IsAllocated)
			{
				valuesPin.Free();
			}
			if (typeTagsPin.IsAllocated)
			{
				typeTagsPin.Free();
			}
		}
	}

	static NativeVmDispatcher()
	{
		loadGate = new object();
		resolveGate = new object();
		prewarmGate = new object();
	}
}
