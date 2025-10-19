using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

// Token: 0x02000685 RID: 1669
public abstract class GClass809
{
	// Token: 0x06003760 RID: 14176 RVA: 0x003489E8 File Offset: 0x00346BE8
	public static bool SetEnabledUniversal(this Component component, bool isEnabled)
	{
		if (component is Behaviour)
		{
			Behaviour behaviour = (Behaviour)component;
			if (behaviour.enabled != isEnabled)
			{
				behaviour.enabled = isEnabled;
				return true;
			}
			return false;
		}
		else if (component is Renderer)
		{
			Renderer renderer = (Renderer)component;
			if (renderer.enabled != isEnabled)
			{
				renderer.enabled = isEnabled;
				return true;
			}
			return false;
		}
		else if (component is LODGroup)
		{
			LODGroup lodgroup = (LODGroup)component;
			if (lodgroup.enabled != isEnabled)
			{
				lodgroup.enabled = isEnabled;
				return true;
			}
			return false;
		}
		else if (component is Collider)
		{
			Collider collider = (Collider)component;
			if (collider.enabled != isEnabled)
			{
				collider.enabled = isEnabled;
				return true;
			}
			return false;
		}
		else
		{
			if (!(component is ParticleSystem))
			{
				return false;
			}
			ParticleSystem particleSystem = (ParticleSystem)component;
			if (particleSystem.isPlaying != isEnabled)
			{
				if (isEnabled)
				{
					particleSystem.Play(true);
				}
				else
				{
					particleSystem.Pause(true);
				}
				return true;
			}
			return false;
		}
	}

	// Token: 0x06003761 RID: 14177 RVA: 0x00348AB8 File Offset: 0x00346CB8
	public static bool IsEnabledUniversal(this Component component)
	{
		if (component is Behaviour)
		{
			return ((Behaviour)component).enabled;
		}
		if (component is Renderer)
		{
			return ((Renderer)component).enabled;
		}
		if (component is LODGroup)
		{
			return ((LODGroup)component).enabled;
		}
		if (component is Collider)
		{
			return ((Collider)component).enabled;
		}
		return component is ParticleSystem && ((ParticleSystem)component).isPlaying;
	}

	// Token: 0x06003762 RID: 14178 RVA: 0x00348B2C File Offset: 0x00346D2C
	public static void SetEnabledUniversal(this List<Component> components, bool isEnabled)
	{
		for (int i = 0; i < components.Count; i++)
		{
			components[i].SetEnabledUniversal(isEnabled);
		}
	}

	// Token: 0x06003763 RID: 14179 RVA: 0x00348B58 File Offset: 0x00346D58
	public static void CopyComponentValues<T>(this Component target, T source) where T : Component
	{
		foreach (PropertyInfo propertyInfo in typeof(T).GetProperties(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
		{
			if (propertyInfo.CanWrite)
			{
				try
				{
					propertyInfo.SetValue(target, propertyInfo.GetValue(source, null), null);
				}
				catch (Exception exception)
				{
					Debug.LogException(exception);
				}
			}
		}
		foreach (FieldInfo fieldInfo in typeof(T).GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
		{
			fieldInfo.SetValue(target, fieldInfo.GetValue(source));
		}
	}
}
