// dnSpy decompiler from Assembly-CSharp.dll class: MainMenu
using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
	private void Start()
	{
		Time.timeScale = 1f;
		this.sounds = PlayerPrefs.GetInt("Sound");
		if (this.sounds == 0)
		{
			this.audiosource.GetComponent<AudioSource>().enabled = false;
			this.on.SetActive(false);
			this.off.SetActive(true);
		}
		if (this.sounds == 1)
		{
			this.audiosource.GetComponent<AudioSource>().enabled = true;
			this.off.SetActive(false);
			this.on.SetActive(true);
		}
		this.quality = PlayerPrefs.GetInt("qualitylvl");
		QualitySettings.SetQualityLevel(this.quality);
		this.setqualityvalues();
		int @int = PlayerPrefs.GetInt("PrivacyCheck");
		if (@int == 0)
		{
			this.PrivacyDialogue.SetActive(true);
		}
		if (@int == 1)
		{
			this.PrivacyDialogue.SetActive(false);
		}
	}

	public void AgreeButton()
	{
		PlayerPrefs.SetInt("Sound", 1);
		this.audiosource.GetComponent<AudioSource>().enabled = true;
		this.off.SetActive(false);
		this.on.SetActive(true);
		PlayerPrefs.SetInt("PrivacyCheck", 1);
		this.PrivacyDialogue.SetActive(false);
	}

	public void Decline()
	{
		Application.Quit();
	}

	public void setqualityvalues()
	{
		if (this.quality == 5)
		{
			this.Mediumquality.SetActive(false);
			this.lowquality.SetActive(false);
			this.highquality.SetActive(true);
		}
		if (this.quality == 3)
		{
			this.highquality.SetActive(false);
			this.lowquality.SetActive(false);
			this.Mediumquality.SetActive(true);
		}
		if (this.quality == 0)
		{
			this.highquality.SetActive(false);
			this.Mediumquality.SetActive(false);
			this.lowquality.SetActive(true);
		}
	}

	private void Update()
	{
	}

	public void onPlay()
	{
		SceneManager.LoadScene("LevelSelection");
	}

	public void onRateus()
	{
		Application.OpenURL("https://play.google.com/store/apps/developer?id=Netchway");
	}

	public void onMoreApp()
	{
		Application.OpenURL("https://play.google.com/store/apps/developer?id=Netchway");
	}

	public void Exit()
	{
		Application.Quit();
	}

	public void onOption()
	{
		this.SettingDialouge.SetActive(true);
	}

	public void OnHighQuality()
	{
		QualitySettings.SetQualityLevel(5);
		PlayerPrefs.SetInt("qualitylvl", 5);
		this.Mediumquality.SetActive(false);
		this.lowquality.SetActive(false);
		this.highquality.SetActive(true);
	}

	public void OnMediumQuality()
	{
		QualitySettings.SetQualityLevel(3);
		PlayerPrefs.SetInt("qualitylvl", 3);
		this.highquality.SetActive(false);
		this.lowquality.SetActive(false);
		this.Mediumquality.SetActive(true);
	}

	public void OnLowQuality()
	{
		QualitySettings.SetQualityLevel(0);
		PlayerPrefs.SetInt("qualitylvl", 0);
		this.highquality.SetActive(false);
		this.Mediumquality.SetActive(false);
		this.lowquality.SetActive(true);
	}

	public void SoundOn()
	{
		PlayerPrefs.SetInt("Sound", 1);
		this.audiosource.GetComponent<AudioSource>().enabled = true;
		this.off.SetActive(false);
		this.on.SetActive(true);
	}

	public void Soundoff()
	{
		PlayerPrefs.SetInt("Sound", 0);
		this.audiosource.GetComponent<AudioSource>().enabled = false;
		this.on.SetActive(false);
		this.off.SetActive(true);
	}

	public void OptionDialougeHide()
	{
		this.SettingDialouge.SetActive(false);
	}

	public GameObject SettingDialouge;

	public int quality;

	public GameObject highquality;

	public GameObject Mediumquality;

	public GameObject lowquality;

	public GameObject on;

	public GameObject off;

	public GameObject audiosource;

	private int sounds;

	public GameObject PrivacyDialogue;
}
