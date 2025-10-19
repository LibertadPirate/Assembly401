using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Ballistics;
using EFT.InventoryLogic;
using Systems.Effects;
using UnityEngine;

// Token: 0x02000F8A RID: 3978
public abstract class GClass1800
{
	// Token: 0x06007C72 RID: 31858 RVA: 0x0046B6B8 File Offset: 0x004698B8
	public static void smethod_0(MethodInfo method)
	{
		RuntimeMethodHandle methodHandle = method.MethodHandle;
		if (methodHandle.Value != IntPtr.Zero)
		{
			methodHandle.GetFunctionPointer();
			RuntimeHelpers.PrepareMethod(methodHandle);
		}
	}

	// Token: 0x06007C73 RID: 31859 RVA: 0x0046B6F0 File Offset: 0x004698F0
	public static void Run()
	{
		Type[] array = new Type[]
		{
			typeof(BallisticsCalculator),
			typeof(EftBulletClass),
			typeof(ItemTemplate),
			typeof(Item),
			typeof(Player),
			typeof(Player.FirearmController),
			typeof(BallisticCollider),
			typeof(BodyPartCollider),
			typeof(InventoryController),
			typeof(WeaponSoundPlayer),
			typeof(BetterAudio),
			typeof(ClientNetworkGameWorld),
			typeof(ClientLocalGameWorld),
			typeof(EffectsCommutator)
		};
		HashSet<Assembly> hashSet = new HashSet<Assembly>(array.Select(new Func<Type, Assembly>(GClass1800.Class1121.class1121_0.method_0)).Distinct<Assembly>());
		Type[] source = hashSet.SelectMany(new Func<Assembly, IEnumerable<Type>>(GClass1800.Class1121.class1121_0.method_1)).ToArray<Type>();
		Type[] array2 = array;
		int i = 0;
		while (i < array2.Length)
		{
			Type type = array2[i];
			if (type.IsGenericTypeDefinition || (type.IsAbstract && !type.IsGenericType))
			{
				goto IL_23A;
			}
			foreach (MethodInfo methodInfo in type.GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy))
			{
				if (!(methodInfo.DeclaringType != null) || hashSet.Contains(methodInfo.DeclaringType.Assembly))
				{
					try
					{
						if (methodInfo.IsGenericMethod)
						{
							Type[] genericArguments = methodInfo.GetGenericArguments();
							if (genericArguments.Length != 1)
							{
								goto IL_225;
							}
							GClass1800.Class1122 @class = new GClass1800.Class1122();
							Type type2 = genericArguments[0];
							@class.tpConstraints = type2.GetGenericParameterConstraints();
							using (IEnumerator<Type> enumerator = source.Where(new Func<Type, bool>(@class.method_0)).GetEnumerator())
							{
								while (enumerator.MoveNext())
								{
									Type type3 = enumerator.Current;
									GClass1800.smethod_0(methodInfo.MakeGenericMethod(new Type[]
									{
										type3
									}));
								}
								goto IL_225;
							}
						}
						GClass1800.smethod_0(methodInfo);
						IL_225:
						goto IL_259;
					}
					catch (Exception exception)
					{
						Debug.LogError(methodInfo.Name);
						Debug.LogException(exception);
						goto IL_259;
					}
					goto IL_23A;
				}
				IL_259:;
			}
			IL_250:
			i++;
			continue;
			IL_23A:
			Debug.LogError("cant warmup abstract or generic class " + type.FullName);
			goto IL_250;
		}
	}

	// Token: 0x0200290B RID: 10507
	[CompilerGenerated]
	[Serializable]
	public class Class1121
	{
		// Token: 0x060121BA RID: 74170 RVA: 0x0023CE9A File Offset: 0x0023B09A
		public Assembly method_0(Type t)
		{
			return t.Assembly;
		}

		// Token: 0x060121BB RID: 74171 RVA: 0x0023CEA2 File Offset: 0x0023B0A2
		public IEnumerable<Type> method_1(Assembly a)
		{
			return a.GetTypes();
		}

		// Token: 0x0400EBC7 RID: 60359
		public static readonly GClass1800.Class1121 class1121_0 = new GClass1800.Class1121();

		// Token: 0x0400EBC8 RID: 60360
		public static Func<Type, Assembly> func_0;

		// Token: 0x0400EBC9 RID: 60361
		public static Func<Assembly, IEnumerable<Type>> func_1;
	}

	// Token: 0x0200290C RID: 10508
	[CompilerGenerated]
	public class Class1122
	{
		// Token: 0x060121BD RID: 74173 RVA: 0x0023CEB2 File Offset: 0x0023B0B2
		public bool method_0(Type x)
		{
			return this.tpConstraints.All(new Func<Type, bool>(x.IsSubclassOf));
		}

		// Token: 0x0400EBCA RID: 60362
		public Type[] tpConstraints;
	}
}
