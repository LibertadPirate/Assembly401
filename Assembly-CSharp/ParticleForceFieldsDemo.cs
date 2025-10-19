using System;
using MirzaBeig.Scripting.Effects;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Token: 0x020006D5 RID: 1749
public class ParticleForceFieldsDemo : MonoBehaviour
{
	// Token: 0x060039F5 RID: 14837 RVA: 0x00351F28 File Offset: 0x00350128
	public void Start()
	{
		if (this.postProcessing)
		{
			this.postProcessingToggle.isOn = this.postProcessing.enabled;
		}
		this.mainModule_0 = this.particleSystem.main;
		this.emissionModule_0 = this.particleSystem.emission;
		this.maxParticlesSlider.value = (float)this.mainModule_0.maxParticles;
		this.particlesPerSecondSlider.value = this.emissionModule_0.rateOverTime.constant;
		this.maxParticlesText.text = "Max Particles: " + this.maxParticlesSlider.value.ToString();
		this.particlesPerSecondText.text = "Particles Per Second: " + this.particlesPerSecondSlider.value.ToString();
		this.attractionParticleForceFieldRadiusSlider.value = this.attractionParticleForceField.radius;
		this.attractionParticleForceFieldMaxForceSlider.value = this.attractionParticleForceField.force;
		this.attractionParticleForceFieldArrivalRadiusSlider.value = this.attractionParticleForceField.arrivalRadius;
		this.attractionParticleForceFieldArrivedRadiusSlider.value = this.attractionParticleForceField.arrivedRadius;
		Vector3 position = this.attractionParticleForceField.transform.position;
		this.attractionParticleForceFieldPositionSliderX.value = position.x;
		this.attractionParticleForceFieldPositionSliderY.value = position.y;
		this.attractionParticleForceFieldPositionSliderZ.value = position.z;
		this.attractionParticleForceFieldRadiusText.text = "Radius: " + this.attractionParticleForceFieldRadiusSlider.value.ToString();
		this.attractionParticleForceFieldMaxForceText.text = "Max Force: " + this.attractionParticleForceFieldMaxForceSlider.value.ToString();
		this.attractionParticleForceFieldArrivalRadiusText.text = "Arrival Radius: " + this.attractionParticleForceFieldArrivalRadiusSlider.value.ToString();
		this.attractionParticleForceFieldArrivedRadiusText.text = "Arrived Radius: " + this.attractionParticleForceFieldArrivedRadiusSlider.value.ToString();
		this.attractionParticleForceFieldPositionTextX.text = "Position X: " + this.attractionParticleForceFieldPositionSliderX.value.ToString();
		this.attractionParticleForceFieldPositionTextY.text = "Position Y: " + this.attractionParticleForceFieldPositionSliderY.value.ToString();
		this.attractionParticleForceFieldPositionTextZ.text = "Position Z: " + this.attractionParticleForceFieldPositionSliderZ.value.ToString();
		this.vortexParticleForceFieldRadiusSlider.value = this.vortexParticleForceField.radius;
		this.vortexParticleForceFieldMaxForceSlider.value = this.vortexParticleForceField.force;
		Vector3 eulerAngles = this.vortexParticleForceField.transform.eulerAngles;
		this.vortexParticleForceFieldRotationSliderX.value = eulerAngles.x;
		this.vortexParticleForceFieldRotationSliderY.value = eulerAngles.y;
		this.vortexParticleForceFieldRotationSliderZ.value = eulerAngles.z;
		Vector3 position2 = this.vortexParticleForceField.transform.position;
		this.vortexParticleForceFieldPositionSliderX.value = position2.x;
		this.vortexParticleForceFieldPositionSliderY.value = position2.y;
		this.vortexParticleForceFieldPositionSliderZ.value = position2.z;
		this.vortexParticleForceFieldRadiusText.text = "Radius: " + this.vortexParticleForceFieldRadiusSlider.value.ToString();
		this.vortexParticleForceFieldMaxForceText.text = "Max Force: " + this.vortexParticleForceFieldMaxForceSlider.value.ToString();
		this.vortexParticleForceFieldRotationTextX.text = "Rotation X: " + this.vortexParticleForceFieldRotationSliderX.value.ToString();
		this.vortexParticleForceFieldRotationTextY.text = "Rotation Y: " + this.vortexParticleForceFieldRotationSliderY.value.ToString();
		this.vortexParticleForceFieldRotationTextZ.text = "Rotation Z: " + this.vortexParticleForceFieldRotationSliderZ.value.ToString();
		this.vortexParticleForceFieldPositionTextX.text = "Position X: " + this.vortexParticleForceFieldPositionSliderX.value.ToString();
		this.vortexParticleForceFieldPositionTextY.text = "Position Y: " + this.vortexParticleForceFieldPositionSliderY.value.ToString();
		this.vortexParticleForceFieldPositionTextZ.text = "Position Z: " + this.vortexParticleForceFieldPositionSliderZ.value.ToString();
	}

	// Token: 0x060039F6 RID: 14838 RVA: 0x003523B8 File Offset: 0x003505B8
	public void Update()
	{
		this.FPSText.text = "FPS: " + (1f / Time.deltaTime).ToString();
		this.particleCountText.text = "Particle Count: " + this.particleSystem.particleCount.ToString();
	}

	// Token: 0x060039F7 RID: 14839 RVA: 0x00352418 File Offset: 0x00350618
	public void ReloadScene()
	{
		SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
	}

	// Token: 0x060039F8 RID: 14840 RVA: 0x0019DC54 File Offset: 0x0019BE54
	public void SetMaxParticles(float value)
	{
		this.mainModule_0.maxParticles = (int)value;
		this.maxParticlesText.text = "Max Particles: " + value.ToString();
	}

	// Token: 0x060039F9 RID: 14841 RVA: 0x0019DC7F File Offset: 0x0019BE7F
	public void SetParticleEmissionPerSecond(float value)
	{
		this.emissionModule_0.rateOverTime = value;
		this.particlesPerSecondText.text = "Particles Per Second: " + value.ToString();
	}

	// Token: 0x060039FA RID: 14842 RVA: 0x0019DCAE File Offset: 0x0019BEAE
	public void SetAttractionParticleForceFieldRadius(float value)
	{
		this.attractionParticleForceField.radius = value;
		this.attractionParticleForceFieldRadiusText.text = "Radius: " + value.ToString();
	}

	// Token: 0x060039FB RID: 14843 RVA: 0x0019DCD8 File Offset: 0x0019BED8
	public void SetAttractionParticleForceFieldMaxForce(float value)
	{
		this.attractionParticleForceField.force = value;
		this.attractionParticleForceFieldMaxForceText.text = "Max Force: " + value.ToString();
	}

	// Token: 0x060039FC RID: 14844 RVA: 0x0019DD02 File Offset: 0x0019BF02
	public void SetAttractionParticleForceFieldArrivalRadius(float value)
	{
		this.attractionParticleForceField.arrivalRadius = value;
		this.attractionParticleForceFieldArrivalRadiusText.text = "Arrival Radius: " + value.ToString();
	}

	// Token: 0x060039FD RID: 14845 RVA: 0x0019DD2C File Offset: 0x0019BF2C
	public void SetAttractionParticleForceFieldArrivedRadius(float value)
	{
		this.attractionParticleForceField.arrivedRadius = value;
		this.attractionParticleForceFieldArrivedRadiusText.text = "Arrived Radius: " + value.ToString();
	}

	// Token: 0x060039FE RID: 14846 RVA: 0x00352438 File Offset: 0x00350638
	public void SetAttractionParticleForceFieldPositionX(float value)
	{
		Vector3 position = this.attractionParticleForceField.transform.position;
		position.x = value;
		this.attractionParticleForceField.transform.position = position;
		this.attractionParticleForceFieldPositionTextX.text = "Position X: " + value.ToString();
	}

	// Token: 0x060039FF RID: 14847 RVA: 0x0035248C File Offset: 0x0035068C
	public void SetAttractionParticleForceFieldPositionY(float value)
	{
		Vector3 position = this.attractionParticleForceField.transform.position;
		position.y = value;
		this.attractionParticleForceField.transform.position = position;
		this.attractionParticleForceFieldPositionTextY.text = "Position Y: " + value.ToString();
	}

	// Token: 0x06003A00 RID: 14848 RVA: 0x003524E0 File Offset: 0x003506E0
	public void SetAttractionParticleForceFieldPositionZ(float value)
	{
		Vector3 position = this.attractionParticleForceField.transform.position;
		position.z = value;
		this.attractionParticleForceField.transform.position = position;
		this.attractionParticleForceFieldPositionTextZ.text = "Position Z: " + value.ToString();
	}

	// Token: 0x06003A01 RID: 14849 RVA: 0x0019DD56 File Offset: 0x0019BF56
	public void SetVortexParticleForceFieldRadius(float value)
	{
		this.vortexParticleForceField.radius = value;
		this.vortexParticleForceFieldRadiusText.text = "Radius: " + value.ToString();
	}

	// Token: 0x06003A02 RID: 14850 RVA: 0x0019DD80 File Offset: 0x0019BF80
	public void SetVortexParticleForceFieldMaxForce(float value)
	{
		this.vortexParticleForceField.force = value;
		this.vortexParticleForceFieldMaxForceText.text = "Max Force: " + value.ToString();
	}

	// Token: 0x06003A03 RID: 14851 RVA: 0x00352534 File Offset: 0x00350734
	public void SetVortexParticleForceFieldRotationX(float value)
	{
		Vector3 eulerAngles = this.vortexParticleForceField.transform.eulerAngles;
		eulerAngles.x = value;
		this.vortexParticleForceField.transform.eulerAngles = eulerAngles;
		this.vortexParticleForceFieldRotationTextX.text = "Rotation X: " + value.ToString();
	}

	// Token: 0x06003A04 RID: 14852 RVA: 0x00352588 File Offset: 0x00350788
	public void SetVortexParticleForceFieldRotationY(float value)
	{
		Vector3 eulerAngles = this.vortexParticleForceField.transform.eulerAngles;
		eulerAngles.y = value;
		this.vortexParticleForceField.transform.eulerAngles = eulerAngles;
		this.vortexParticleForceFieldRotationTextY.text = "Rotation Y: " + value.ToString();
	}

	// Token: 0x06003A05 RID: 14853 RVA: 0x003525DC File Offset: 0x003507DC
	public void SetVortexParticleForceFieldRotationZ(float value)
	{
		Vector3 eulerAngles = this.vortexParticleForceField.transform.eulerAngles;
		eulerAngles.z = value;
		this.vortexParticleForceField.transform.eulerAngles = eulerAngles;
		this.vortexParticleForceFieldRotationTextZ.text = "Rotation Z: " + value.ToString();
	}

	// Token: 0x06003A06 RID: 14854 RVA: 0x00352630 File Offset: 0x00350830
	public void SetVortexParticleForceFieldPositionX(float value)
	{
		Vector3 position = this.vortexParticleForceField.transform.position;
		position.x = value;
		this.vortexParticleForceField.transform.position = position;
		this.vortexParticleForceFieldPositionTextX.text = "Position X: " + value.ToString();
	}

	// Token: 0x06003A07 RID: 14855 RVA: 0x00352684 File Offset: 0x00350884
	public void SetVortexParticleForceFieldPositionY(float value)
	{
		Vector3 position = this.vortexParticleForceField.transform.position;
		position.y = value;
		this.vortexParticleForceField.transform.position = position;
		this.vortexParticleForceFieldPositionTextY.text = "Position Y: " + value.ToString();
	}

	// Token: 0x06003A08 RID: 14856 RVA: 0x003526D8 File Offset: 0x003508D8
	public void SetVortexParticleForceFieldPositionZ(float value)
	{
		Vector3 position = this.vortexParticleForceField.transform.position;
		position.z = value;
		this.vortexParticleForceField.transform.position = position;
		this.vortexParticleForceFieldPositionTextZ.text = "Position Z: " + value.ToString();
	}

	// Token: 0x04002E3A RID: 11834
	[Header("Overview")]
	public CustomTextMeshProUGUI FPSText;

	// Token: 0x04002E3B RID: 11835
	public CustomTextMeshProUGUI particleCountText;

	// Token: 0x04002E3C RID: 11836
	public Toggle postProcessingToggle;

	// Token: 0x04002E3D RID: 11837
	public MonoBehaviour postProcessing;

	// Token: 0x04002E3E RID: 11838
	[Header("Particle System Settings")]
	public ParticleSystem particleSystem;

	// Token: 0x04002E3F RID: 11839
	private ParticleSystem.MainModule mainModule_0;

	// Token: 0x04002E40 RID: 11840
	private ParticleSystem.EmissionModule emissionModule_0;

	// Token: 0x04002E41 RID: 11841
	public CustomTextMeshProUGUI maxParticlesText;

	// Token: 0x04002E42 RID: 11842
	public CustomTextMeshProUGUI particlesPerSecondText;

	// Token: 0x04002E43 RID: 11843
	public Slider maxParticlesSlider;

	// Token: 0x04002E44 RID: 11844
	public Slider particlesPerSecondSlider;

	// Token: 0x04002E45 RID: 11845
	[Header("Attraction Particle Force Field Settings")]
	public AttractionParticleForceField attractionParticleForceField;

	// Token: 0x04002E46 RID: 11846
	public CustomTextMeshProUGUI attractionParticleForceFieldRadiusText;

	// Token: 0x04002E47 RID: 11847
	public CustomTextMeshProUGUI attractionParticleForceFieldMaxForceText;

	// Token: 0x04002E48 RID: 11848
	public CustomTextMeshProUGUI attractionParticleForceFieldArrivalRadiusText;

	// Token: 0x04002E49 RID: 11849
	public CustomTextMeshProUGUI attractionParticleForceFieldArrivedRadiusText;

	// Token: 0x04002E4A RID: 11850
	public CustomTextMeshProUGUI attractionParticleForceFieldPositionTextX;

	// Token: 0x04002E4B RID: 11851
	public CustomTextMeshProUGUI attractionParticleForceFieldPositionTextY;

	// Token: 0x04002E4C RID: 11852
	public CustomTextMeshProUGUI attractionParticleForceFieldPositionTextZ;

	// Token: 0x04002E4D RID: 11853
	public Slider attractionParticleForceFieldRadiusSlider;

	// Token: 0x04002E4E RID: 11854
	public Slider attractionParticleForceFieldMaxForceSlider;

	// Token: 0x04002E4F RID: 11855
	public Slider attractionParticleForceFieldArrivalRadiusSlider;

	// Token: 0x04002E50 RID: 11856
	public Slider attractionParticleForceFieldArrivedRadiusSlider;

	// Token: 0x04002E51 RID: 11857
	public Slider attractionParticleForceFieldPositionSliderX;

	// Token: 0x04002E52 RID: 11858
	public Slider attractionParticleForceFieldPositionSliderY;

	// Token: 0x04002E53 RID: 11859
	public Slider attractionParticleForceFieldPositionSliderZ;

	// Token: 0x04002E54 RID: 11860
	[Header("Vortex Particle Force Field Settings")]
	public VortexParticleForceField vortexParticleForceField;

	// Token: 0x04002E55 RID: 11861
	public CustomTextMeshProUGUI vortexParticleForceFieldRadiusText;

	// Token: 0x04002E56 RID: 11862
	public CustomTextMeshProUGUI vortexParticleForceFieldMaxForceText;

	// Token: 0x04002E57 RID: 11863
	public CustomTextMeshProUGUI vortexParticleForceFieldRotationTextX;

	// Token: 0x04002E58 RID: 11864
	public CustomTextMeshProUGUI vortexParticleForceFieldRotationTextY;

	// Token: 0x04002E59 RID: 11865
	public CustomTextMeshProUGUI vortexParticleForceFieldRotationTextZ;

	// Token: 0x04002E5A RID: 11866
	public CustomTextMeshProUGUI vortexParticleForceFieldPositionTextX;

	// Token: 0x04002E5B RID: 11867
	public CustomTextMeshProUGUI vortexParticleForceFieldPositionTextY;

	// Token: 0x04002E5C RID: 11868
	public CustomTextMeshProUGUI vortexParticleForceFieldPositionTextZ;

	// Token: 0x04002E5D RID: 11869
	public Slider vortexParticleForceFieldRadiusSlider;

	// Token: 0x04002E5E RID: 11870
	public Slider vortexParticleForceFieldMaxForceSlider;

	// Token: 0x04002E5F RID: 11871
	public Slider vortexParticleForceFieldRotationSliderX;

	// Token: 0x04002E60 RID: 11872
	public Slider vortexParticleForceFieldRotationSliderY;

	// Token: 0x04002E61 RID: 11873
	public Slider vortexParticleForceFieldRotationSliderZ;

	// Token: 0x04002E62 RID: 11874
	public Slider vortexParticleForceFieldPositionSliderX;

	// Token: 0x04002E63 RID: 11875
	public Slider vortexParticleForceFieldPositionSliderY;

	// Token: 0x04002E64 RID: 11876
	public Slider vortexParticleForceFieldPositionSliderZ;
}
