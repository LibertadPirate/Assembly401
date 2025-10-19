using System;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;

// Token: 0x020021E4 RID: 8676
public class Class3647
{
	// Token: 0x06010CAF RID: 68783 RVA: 0x00640F54 File Offset: 0x0063F154
	static Class3647()
	{
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		Class3647.Delegate13_0 = new Class3647.Delegate13(Class3647.smethod_1);
		Stream stream_ = Class3649.smethod_0(executingAssembly.GetManifestResourceStream(Class3647.Delegate13_0(0)));
		Class3647.String_0 = new Class3647.Class3648().method_1(stream_);
	}

	// Token: 0x06010CB0 RID: 68784 RVA: 0x0022E8FB File Offset: 0x0022CAFB
	public static string smethod_0(int int_0)
	{
		return (string)((Hashtable)AppDomain.CurrentDomain.GetData(Class3647.String_0))[int_0];
	}

	// Token: 0x06010CB1 RID: 68785 RVA: 0x00640FA4 File Offset: 0x0063F1A4
	public static string smethod_1(int int_0)
	{
		char[] array = "9\u0011/.\u001e".ToCharArray();
		int num = array.Length;
		while (--num >= 0)
		{
			array[num] = (char)((int)(array[num] ^ 'Z') ^ int_0);
		}
		return new string(array);
	}

	// Token: 0x0400CEFE RID: 52990
	[NonSerialized]
	public static string String_0;

	// Token: 0x0400CEFF RID: 52991
	[NonSerialized]
	public static Class3647.Delegate13 Delegate13_0;

	// Token: 0x02003927 RID: 14631
	// (Invoke) Token: 0x060159DA RID: 88538
	public delegate string Delegate13(int int_0);

	// Token: 0x02003928 RID: 14632
	public class Class3648
	{
		// Token: 0x060159DD RID: 88541 RVA: 0x0071F234 File Offset: 0x0071D434
		public MethodBuilder method_0(TypeBuilder typeBuilder_0)
		{
			byte[] array = Convert.FromBase64String("WT+0Y3IKPO5JDEszF8UCAUk2Pg9zSXR+JVQ06j1rbhyUfG9dBhVoNdRcMzcLTRRGQE47R2V0VHldZUZyb20uYW5kbGU7Z2V0X05hbWU7SW5kZXhPZjtFeGl0O2dldF9GcmFtZUNvdW50O2dldF9MZW5ndGg7UmVhZFN0cmluZztBZGQ7Z2V0X1Bvc2l0aW9uO2dldF9DdXJyZW50RG9tYWluO1NldERhdGE7UnVudGltZU1ldGhvZDtTeXN0ZW0uRGlhZ25vc3RpY3MuU3RhY2tUcmFjZTtTeXN0ZW0uRGlhZ25vc3RpY3MuU3RhY2tGcmFtZTsxNjg1OTtTeXN0ZW0uRW52aXJvbm1lbnQ7ZGU0ZG90O1NpbXBsZUFzc2VtYmx5RXhwbG9yZXI7YmFiZWx2bTtzbW9rZXRlc3Q=");
			array[0] = (array[0] ^ 30);
			array[1] = (array[1] ^ 90);
			array[2] = (array[2] ^ 192);
			array[3] = (array[3] ^ 37);
			array[4] = (array[4] ^ 0);
			array[5] = (array[5] ^ 107);
			array[6] = (array[6] ^ 81);
			array[7] = (array[7] ^ 139);
			array[8] = (array[8] ^ 114);
			array[9] = (array[9] ^ 75);
			array[10] = (array[10] ^ 46);
			array[11] = (array[11] ^ 71);
			array[12] = (array[12] ^ 90);
			array[13] = (array[13] ^ 160);
			array[14] = (array[14] ^ 118);
			array[15] = (array[15] ^ 105);
			array[16] = (array[16] ^ 38);
			array[17] = (array[17] ^ 82);
			array[18] = (array[18] ^ 5);
			array[19] = (array[19] ^ 104);
			array[20] = (array[20] ^ 22);
			array[21] = (array[21] ^ 61);
			array[22] = (array[22] ^ 43);
			array[23] = (array[23] ^ 58);
			array[24] = (array[24] ^ 64);
			array[25] = (array[25] ^ 55);
			array[26] = (array[26] ^ 88);
			array[27] = (array[27] ^ 139);
			array[28] = (array[28] ^ 79);
			array[29] = (array[29] ^ 2);
			array[56] = (array[56] ^ 45);
			array[31] = (array[31] ^ 123);
			array[32] = (array[32] ^ 192);
			array[33] = (array[33] ^ 5);
			array[34] = (array[34] ^ 31);
			array[35] = (array[35] ^ 56);
			array[36] = (array[36] ^ 61);
			array[37] = (array[37] ^ 46);
			array[38] = (array[38] ^ 15);
			array[39] = (array[39] ^ 80);
			array[40] = (array[40] ^ 160);
			array[41] = (array[41] ^ 3);
			array[42] = (array[42] ^ 117);
			array[43] = (array[43] ^ 66);
			array[44] = (array[44] ^ 103);
			array[45] = (array[45] ^ 33);
			array[46] = (array[46] ^ 90);
			array[47] = (array[47] ^ 39);
			array[48] = (array[48] ^ 45);
			array[49] = (array[49] ^ 43);
			array[62] = (array[62] ^ 102);
			string[] array2 = Encoding.UTF8.GetString(array).Split(new char[]
			{
				';'
			});
			MethodBuilder methodBuilder = typeBuilder_0.DefineMethod("?", MethodAttributes.FamANDAssem | MethodAttributes.Family | MethodAttributes.Static | MethodAttributes.HideBySig);
			Type type = Type.GetType(array2[17]);
			ConstructorInfo constructor = type.GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[0], null);
			MethodInfo method = type.GetMethod(array2[0], BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[]
			{
				typeof(int)
			}, null);
			MethodInfo method2 = Type.GetType(array2[18]).GetMethod(array2[1], BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[0], null);
			MethodInfo method3 = typeof(MemberInfo).GetMethod(array2[2], BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[0], null);
			MethodInfo method4 = typeof(Type).GetMethod(array2[4], BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[0], null);
			MethodInfo method5 = typeof(string).GetMethod("IndexOf", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[]
			{
				typeof(string),
				typeof(StringComparison)
			}, null);
			MethodInfo method6 = typeof(Environment).GetMethod(array2[8], BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[]
			{
				typeof(int)
			}, null);
			MethodInfo method7 = typeof(StackTrace).GetMethod(array2[9], BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[0], null);
			MethodInfo method8 = typeof(Stream).GetMethod(array2[10], BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[0], null);
			ConstructorInfo constructor2 = typeof(BinaryReader).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[]
			{
				typeof(Stream)
			}, null);
			ConstructorInfo constructor3 = typeof(Hashtable).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[0], null);
			MethodInfo method9 = typeof(BinaryReader).GetMethod(array2[11], BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[0], null);
			MethodInfo method10 = typeof(Hashtable).GetMethod(array2[12], BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[]
			{
				typeof(object),
				typeof(object)
			}, null);
			MethodInfo method11 = typeof(Stream).GetMethod(array2[13], BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[0], null);
			MethodInfo method12 = typeof(AppDomain).GetMethod(array2[14], BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[0], null);
			MethodInfo method13 = typeof(AppDomain).GetMethod(array2[15], BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[]
			{
				typeof(string),
				typeof(object)
			}, null);
			methodBuilder.SetReturnType(typeof(string));
			methodBuilder.SetParameters(new Type[]
			{
				typeof(Stream)
			});
			methodBuilder.DefineParameter(1, ParameterAttributes.None, "a");
			ILGenerator ilgenerator = methodBuilder.GetILGenerator();
			ilgenerator.DeclareLocal(type);
			ilgenerator.DeclareLocal(typeof(long));
			ilgenerator.DeclareLocal(typeof(BinaryReader));
			ilgenerator.DeclareLocal(typeof(Hashtable));
			ilgenerator.DeclareLocal(typeof(string));
			ilgenerator.DeclareLocal(typeof(int));
			ilgenerator.DeclareLocal(typeof(Type));
			ilgenerator.DeclareLocal(typeof(string));
			Label label = ilgenerator.DefineLabel();
			Label label2 = ilgenerator.DefineLabel();
			Label label3 = ilgenerator.DefineLabel();
			Label label4 = ilgenerator.DefineLabel();
			Label label5 = ilgenerator.DefineLabel();
			Label label6 = ilgenerator.DefineLabel();
			Label label7 = ilgenerator.DefineLabel();
			ilgenerator.Emit(OpCodes.Newobj, constructor);
			ilgenerator.Emit(OpCodes.Stloc_0);
			ilgenerator.Emit(OpCodes.Ldc_I4_0);
			ilgenerator.Emit(OpCodes.Stloc_S, 5);
			ilgenerator.Emit(OpCodes.Br, label);
			ilgenerator.MarkLabel(label5);
			ilgenerator.Emit(OpCodes.Ldloc_0);
			ilgenerator.Emit(OpCodes.Ldloc_S, 5);
			ilgenerator.Emit(OpCodes.Callvirt, method);
			ilgenerator.Emit(OpCodes.Callvirt, method2);
			ilgenerator.Emit(OpCodes.Callvirt, method3);
			ilgenerator.Emit(OpCodes.Stloc_S, 6);
			ilgenerator.Emit(OpCodes.Ldloc_S, 6);
			ilgenerator.Emit(OpCodes.Brfalse, label2);
			ilgenerator.Emit(OpCodes.Ldloc_S, 6);
			ilgenerator.Emit(OpCodes.Callvirt, method4);
			ilgenerator.Emit(OpCodes.Stloc_S, 7);
			ilgenerator.Emit(OpCodes.Ldloc_S, 7);
			ilgenerator.Emit(OpCodes.Ldstr, array2[21]);
			ilgenerator.Emit(OpCodes.Ldc_I4_5);
			ilgenerator.Emit(OpCodes.Callvirt, method5);
			ilgenerator.Emit(OpCodes.Ldc_I4_M1);
			ilgenerator.Emit(OpCodes.Bne_Un, label3);
			ilgenerator.Emit(OpCodes.Ldloc_S, 7);
			ilgenerator.Emit(OpCodes.Ldstr, array2[22]);
			ilgenerator.Emit(OpCodes.Ldc_I4_5);
			ilgenerator.Emit(OpCodes.Callvirt, method5);
			ilgenerator.Emit(OpCodes.Ldc_I4_M1);
			ilgenerator.Emit(OpCodes.Bne_Un, label3);
			ilgenerator.Emit(OpCodes.Ldloc_S, 7);
			ilgenerator.Emit(OpCodes.Ldstr, array2[23]);
			ilgenerator.Emit(OpCodes.Ldc_I4_5);
			ilgenerator.Emit(OpCodes.Callvirt, method5);
			ilgenerator.Emit(OpCodes.Ldc_I4_M1);
			ilgenerator.Emit(OpCodes.Bne_Un, label3);
			ilgenerator.Emit(OpCodes.Ldloc_S, 7);
			ilgenerator.Emit(OpCodes.Ldstr, array2[24]);
			ilgenerator.Emit(OpCodes.Ldc_I4_5);
			ilgenerator.Emit(OpCodes.Callvirt, method5);
			ilgenerator.Emit(OpCodes.Ldc_I4_M1);
			ilgenerator.Emit(OpCodes.Beq, label4);
			ilgenerator.MarkLabel(label3);
			ilgenerator.Emit(OpCodes.Ldc_I4_0);
			ilgenerator.Emit(OpCodes.Call, method6);
			ilgenerator.MarkLabel(label4);
			ilgenerator.Emit(OpCodes.Ldloc_S, 5);
			ilgenerator.Emit(OpCodes.Ldc_I4_1);
			ilgenerator.Emit(OpCodes.Add);
			ilgenerator.Emit(OpCodes.Stloc_S, 5);
			ilgenerator.MarkLabel(label);
			ilgenerator.Emit(OpCodes.Ldloc_S, 5);
			ilgenerator.Emit(OpCodes.Ldloc_0);
			ilgenerator.Emit(OpCodes.Callvirt, method7);
			ilgenerator.Emit(OpCodes.Blt, label5);
			ilgenerator.MarkLabel(label2);
			ilgenerator.Emit(OpCodes.Ldarg_0);
			ilgenerator.Emit(OpCodes.Callvirt, method8);
			ilgenerator.Emit(OpCodes.Stloc_1);
			ilgenerator.Emit(OpCodes.Ldarg_0);
			ilgenerator.Emit(OpCodes.Newobj, constructor2);
			ilgenerator.Emit(OpCodes.Stloc_2);
			ilgenerator.Emit(OpCodes.Newobj, constructor3);
			ilgenerator.Emit(OpCodes.Stloc_3);
			ilgenerator.Emit(OpCodes.Ldloc_2);
			ilgenerator.Emit(OpCodes.Callvirt, method9);
			ilgenerator.Emit(OpCodes.Stloc_S, 4);
			ilgenerator.Emit(OpCodes.Ldloc_3);
			ilgenerator.Emit(OpCodes.Ldc_I4_M1);
			ilgenerator.Emit(OpCodes.Box, typeof(int));
			ilgenerator.Emit(OpCodes.Ldloc_S, 4);
			ilgenerator.Emit(OpCodes.Callvirt, method10);
			ilgenerator.Emit(OpCodes.Br, label6);
			ilgenerator.MarkLabel(label7);
			ilgenerator.Emit(OpCodes.Ldloc_3);
			ilgenerator.Emit(OpCodes.Ldarg_0);
			ilgenerator.Emit(OpCodes.Callvirt, method11);
			ilgenerator.Emit(OpCodes.Conv_I4);
			ilgenerator.Emit(OpCodes.Ldc_I4, 67);
			ilgenerator.Emit(OpCodes.Add);
			int arg = int.Parse(array2[19]);
			ilgenerator.Emit(OpCodes.Ldc_I4, arg);
			ilgenerator.Emit(OpCodes.Xor);
			ilgenerator.Emit(OpCodes.Box, typeof(int));
			ilgenerator.Emit(OpCodes.Ldloc_2);
			ilgenerator.Emit(OpCodes.Callvirt, method9);
			ilgenerator.Emit(OpCodes.Callvirt, method10);
			ilgenerator.MarkLabel(label6);
			ilgenerator.Emit(OpCodes.Ldarg_0);
			ilgenerator.Emit(OpCodes.Callvirt, method11);
			ilgenerator.Emit(OpCodes.Ldloc_1);
			ilgenerator.Emit(OpCodes.Blt, label7);
			ilgenerator.Emit(OpCodes.Call, method12);
			ilgenerator.Emit(OpCodes.Ldloc_S, 4);
			ilgenerator.Emit(OpCodes.Ldloc_3);
			ilgenerator.Emit(OpCodes.Callvirt, method13);
			ilgenerator.Emit(OpCodes.Ldloc_S, 4);
			ilgenerator.Emit(OpCodes.Ret);
			return methodBuilder;
		}

		// Token: 0x060159DE RID: 88542 RVA: 0x0071FEB8 File Offset: 0x0071E0B8
		public string method_1(Stream stream_0)
		{
			TypeBuilder typeBuilder = AppDomain.CurrentDomain.DefineDynamicAssembly(new AssemblyName
			{
				Name = "?"
			}, AssemblyBuilderAccess.Run).DefineDynamicModule("?").DefineType("?", TypeAttributes.NotPublic);
			this.method_0(typeBuilder);
			return (string)typeBuilder.CreateType().InvokeMember("?", BindingFlags.Static | BindingFlags.Public | BindingFlags.InvokeMethod, null, null, new object[]
			{
				stream_0
			});
		}
	}
}
