// dnSpy decompiler from Assembly-CSharp.dll class: itwana
using System;
using System.Collections;
using UnityEngine;

public class itwana : MonoBehaviour
{
	private void Start()
	{
		this.pos = base.transform.localPosition;
		this.scal = base.transform.localScale;
		this.rot = base.transform.localEulerAngles;
		this.start();
		this.b = 2;
		if (this.repeat)
		{
			base.InvokeRepeating("check", 0f, 0.1f);
		}
	}

	private void check()
	{
		this.gb = GameObject.Find(base.gameObject.name);
		if (this.gb == null)
		{
			this.isActive = false;
			this.itw = base.GetComponents<iTween>();
			if (this.itw.Length != 0)
			{
			}
			base.transform.localPosition = this.pos;
			base.transform.localScale = this.scal;
			base.transform.localEulerAngles = this.rot;
			this.b = 3;
		}
		if (this.gb != null && this.b == 3)
		{
			MonoBehaviour.print("active again");
			this.start();
			this.b = 4;
		}
	}

	private void start()
	{
		this.hash = new Hashtable();
		if (this.type == itwana.Type.Scale)
		{
			this.ScaleMethods();
		}
		else if (this.type == itwana.Type.Move)
		{
			this.MoveMethods();
		}
		else if (this.type == itwana.Type.Rotate)
		{
			this.RotateMethods();
		}
		else if (this.type == itwana.Type.Stab)
		{
			this.StabMethod();
		}
		else if (this.type == itwana.Type.FollowPath)
		{
			this.MovePathMethod();
		}
		else if (this.type == itwana.Type.Audio)
		{
			this.AudioMethods();
		}
		else
		{
			UnityEngine.Debug.Log("Select Correct type of itween");
		}
	}

	private void Update()
	{
		if (this.a >= 1 && this.a < 27)
		{
			if (this.Onclickhelp && this.a == 1)
			{
				iTween.ScaleTo(base.gameObject, this.hash);
				this.a = 27;
			}
			if (this.Onclickhelp && this.a == 2)
			{
				iTween.ScaleFrom(base.gameObject, this.hash);
				this.a = 27;
			}
			if (this.Onclickhelp && this.a == 3)
			{
				iTween.ScaleAdd(base.gameObject, this.hash);
				this.a = 27;
			}
			if (this.Onclickhelp && this.a == 4)
			{
				iTween.ScaleUpdate(base.gameObject, this.hash);
				this.a = 27;
			}
			if (this.Onclickhelp && this.a == 5)
			{
				iTween.ScaleBy(base.gameObject, this.hash);
				this.a = 27;
			}
			if (this.Onclickhelp && this.a == 6)
			{
				iTween.PunchScale(base.gameObject, this.hash);
				this.a = 27;
			}
			if (this.Onclickhelp && this.a == 7)
			{
				iTween.ShakeScale(base.gameObject, this.hash);
				this.a = 27;
			}
			if (this.Onclickhelp && this.a == 8)
			{
				iTween.MoveTo(base.gameObject, this.hash);
				this.a = 27;
			}
			if (this.Onclickhelp && this.a == 9)
			{
				iTween.MoveFrom(base.gameObject, this.hash);
				this.a = 27;
			}
			if (this.Onclickhelp && this.a == 10)
			{
				iTween.MoveAdd(base.gameObject, this.hash);
				this.a = 27;
			}
			if (this.Onclickhelp && this.a == 11)
			{
				iTween.MoveUpdate(base.gameObject, this.hash);
				this.a = 27;
			}
			if (this.Onclickhelp && this.a == 12)
			{
				iTween.MoveBy(base.gameObject, this.hash);
				this.a = 27;
			}
			if (this.Onclickhelp && this.a == 13)
			{
				iTween.PunchPosition(base.gameObject, this.hash);
				this.a = 27;
			}
			if (this.Onclickhelp && this.a == 14)
			{
				iTween.ShakePosition(base.gameObject, this.hash);
				this.a = 27;
			}
			if (this.Onclickhelp && this.a == 15)
			{
				iTween.RotateTo(base.gameObject, this.hash);
				this.a = 27;
			}
			if (this.Onclickhelp && this.a == 16)
			{
				iTween.RotateFrom(base.gameObject, this.hash);
				this.a = 27;
			}
			if (this.Onclickhelp && this.a == 17)
			{
				iTween.RotateAdd(base.gameObject, this.hash);
				this.a = 27;
			}
			if (this.Onclickhelp && this.a == 18)
			{
				iTween.RotateUpdate(base.gameObject, this.hash);
				this.a = 27;
			}
			if (this.Onclickhelp && this.a == 19)
			{
				iTween.RotateBy(base.gameObject, this.hash);
				this.a = 27;
			}
			if (this.Onclickhelp && this.a == 20)
			{
				iTween.PunchRotation(base.gameObject, this.hash);
				this.a = 27;
			}
			if (this.Onclickhelp && this.a == 21)
			{
				iTween.ShakeRotation(base.gameObject, this.hash);
				this.a = 27;
			}
			if (this.Onclickhelp && this.a == 22)
			{
				iTween.Stab(base.gameObject, this.hash);
				this.a = 27;
			}
			if (this.Onclickhelp && this.a == 23)
			{
				iTween.MoveTo(base.gameObject, this.hash);
				this.a = 27;
			}
			if (this.Onclickhelp && this.a == 24)
			{
				iTween.AudioTo(base.gameObject, this.hash);
				this.a = 27;
			}
			if (this.Onclickhelp && this.a == 25)
			{
				iTween.AudioFrom(base.gameObject, this.hash);
				this.a = 27;
			}
			if (this.Onclickhelp && this.a == 26)
			{
				iTween.AudioUpdate(base.gameObject, this.hash);
				this.a = 27;
			}
		}
		if (!this.Onclickhelp && this.a == 4)
		{
			iTween.ScaleUpdate(base.gameObject, this.hash);
		}
		if (!this.Onclickhelp && this.a == 11)
		{
			iTween.MoveUpdate(base.gameObject, this.hash);
		}
		if (!this.Onclickhelp && this.a == 18)
		{
			iTween.RotateUpdate(base.gameObject, this.hash);
		}
		if (!this.Onclickhelp && this.a == 26)
		{
			iTween.AudioUpdate(base.gameObject, this.hash);
		}
	}

	public void OnClickTwana()
	{
		MonoBehaviour.print("enter");
		this.Onclickhelp = true;
	}

	private void MovePathMethod()
	{
		this.hash.Add("path", iTweenPath.GetPath(this.pathName));
		this.hash.Add("EaseType", string.Empty + this.easeType);
		this.hash.Add("LoopType", string.Empty + this.loopType);
		this.hash.Add("time", this.time);
		this.hash.Add("delay", this.delay);
		if (!this.Onclick)
		{
			iTween.MoveTo(base.gameObject, this.hash);
		}
		this.a = 23;
	}

	private void AudioMethods()
	{
		if (this.method == itwana.Method.To)
		{
			this.hash.Add("time", this.time);
			this.hash.Add("delay", this.delay);
			if (!this.Onclick)
			{
				iTween.AudioTo(base.gameObject, this.hash);
			}
			this.a = 24;
		}
		else if (this.method == itwana.Method.From)
		{
			this.hash.Add("time", this.time);
			this.hash.Add("delay", this.delay);
			if (!this.Onclick)
			{
				iTween.AudioFrom(base.gameObject, this.hash);
			}
			this.a = 25;
		}
		else if (this.method == itwana.Method.Update)
		{
			this.hash.Add("time", this.time);
			this.hash.Add("delay", this.delay);
			if (!this.Onclick)
			{
				iTween.AudioFrom(base.gameObject, this.hash);
			}
			this.a = 26;
		}
		else
		{
			UnityEngine.Debug.Log("there is no method in Type " + this.type);
		}
	}

	private void StabMethod()
	{
		this.hash.Add("Audioclip", this.clip);
		this.hash.Add("pitch", this.pitch);
		this.hash.Add("volume", this.volume);
		if (!this.Onclick)
		{
			iTween.Stab(base.gameObject, this.hash);
		}
		this.a = 22;
	}

	private void ScaleMethods()
	{
		if (this.method == itwana.Method.To)
		{
			if (this.axis == itwana.Axis.X)
			{
				this.y = base.gameObject.transform.localScale.y;
				this.z = base.gameObject.transform.localScale.z;
				this.hash.Add("x", this.x);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.ScaleTo(base.gameObject, this.hash);
				}
				this.a = 1;
			}
			else if (this.axis == itwana.Axis.Y)
			{
				this.x = base.gameObject.transform.localScale.x;
				this.z = base.gameObject.transform.localScale.z;
				this.hash.Add("y", this.y);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.ScaleTo(base.gameObject, this.hash);
				}
				this.a = 1;
			}
			else if (this.axis == itwana.Axis.Z)
			{
				this.x = base.gameObject.transform.localScale.x;
				this.y = base.gameObject.transform.localScale.y;
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.ScaleTo(base.gameObject, this.hash);
				}
				this.a = 1;
			}
			else if (this.axis == itwana.Axis.XY)
			{
				this.z = base.gameObject.transform.localScale.z;
				this.hash.Add("x", this.x);
				this.hash.Add("y", this.y);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.ScaleTo(base.gameObject, this.hash);
				}
				this.a = 1;
			}
			else if (this.axis == itwana.Axis.XZ)
			{
				this.y = base.gameObject.transform.localScale.y;
				this.hash.Add("x", this.x);
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.ScaleTo(base.gameObject, this.hash);
				}
				this.a = 1;
			}
			else if (this.axis == itwana.Axis.YZ)
			{
				this.x = base.gameObject.transform.localScale.x;
				this.hash.Add("y", this.y);
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.ScaleTo(base.gameObject, this.hash);
				}
				this.a = 1;
			}
			else if (this.axis == itwana.Axis.XYZ)
			{
				this.hash.Add("x", this.x);
				this.hash.Add("y", this.y);
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.ScaleTo(base.gameObject, this.hash);
				}
				this.a = 1;
			}
		}
		else if (this.method == itwana.Method.From)
		{
			if (this.axis == itwana.Axis.X)
			{
				this.y = base.gameObject.transform.localScale.y;
				this.z = base.gameObject.transform.localScale.z;
				this.hash.Add("x", this.x);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.ScaleFrom(base.gameObject, this.hash);
				}
				this.a = 2;
			}
			else if (this.axis == itwana.Axis.Y)
			{
				this.x = base.gameObject.transform.localScale.x;
				this.z = base.gameObject.transform.localScale.z;
				this.hash.Add("y", this.y);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.ScaleFrom(base.gameObject, this.hash);
				}
				this.a = 2;
			}
			else if (this.axis == itwana.Axis.Z)
			{
				this.x = base.gameObject.transform.localScale.x;
				this.y = base.gameObject.transform.localScale.y;
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.ScaleFrom(base.gameObject, this.hash);
				}
				this.a = 2;
			}
			else if (this.axis == itwana.Axis.XY)
			{
				this.z = base.gameObject.transform.localScale.z;
				this.hash.Add("x", this.x);
				this.hash.Add("y", this.y);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.ScaleFrom(base.gameObject, this.hash);
				}
				this.a = 2;
			}
			else if (this.axis == itwana.Axis.XZ)
			{
				this.y = base.gameObject.transform.localScale.y;
				this.hash.Add("x", this.x);
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.ScaleFrom(base.gameObject, this.hash);
				}
				this.a = 2;
			}
			else if (this.axis == itwana.Axis.YZ)
			{
				this.x = base.gameObject.transform.localScale.x;
				this.hash.Add("y", this.y);
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.ScaleFrom(base.gameObject, this.hash);
				}
				this.a = 2;
			}
			else if (this.axis == itwana.Axis.XYZ)
			{
				this.hash.Add("x", this.x);
				this.hash.Add("y", this.y);
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.ScaleFrom(base.gameObject, this.hash);
				}
				this.a = 2;
			}
		}
		else if (this.method == itwana.Method.Add)
		{
			if (this.axis == itwana.Axis.X)
			{
				this.y = base.gameObject.transform.localScale.y;
				this.z = base.gameObject.transform.localScale.z;
				this.hash.Add("x", this.x);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.ScaleAdd(base.gameObject, this.hash);
				}
				this.a = 3;
			}
			else if (this.axis == itwana.Axis.Y)
			{
				this.x = base.gameObject.transform.localScale.x;
				this.z = base.gameObject.transform.localScale.z;
				this.hash.Add("y", this.y);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.ScaleAdd(base.gameObject, this.hash);
				}
				this.a = 3;
			}
			else if (this.axis == itwana.Axis.Z)
			{
				this.x = base.gameObject.transform.localScale.x;
				this.y = base.gameObject.transform.localScale.y;
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.ScaleAdd(base.gameObject, this.hash);
				}
				this.a = 3;
			}
			else if (this.axis == itwana.Axis.XY)
			{
				this.z = base.gameObject.transform.localScale.z;
				this.hash.Add("x", this.x);
				this.hash.Add("y", this.y);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.ScaleAdd(base.gameObject, this.hash);
				}
				this.a = 3;
			}
			else if (this.axis == itwana.Axis.XZ)
			{
				this.y = base.gameObject.transform.localScale.y;
				this.hash.Add("x", this.x);
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.ScaleAdd(base.gameObject, this.hash);
				}
				this.a = 3;
			}
			else if (this.axis == itwana.Axis.YZ)
			{
				this.x = base.gameObject.transform.localScale.x;
				this.hash.Add("y", this.y);
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.ScaleAdd(base.gameObject, this.hash);
				}
				this.a = 3;
			}
			else if (this.axis == itwana.Axis.XYZ)
			{
				this.hash.Add("x", this.x);
				this.hash.Add("y", this.y);
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.ScaleAdd(base.gameObject, this.hash);
				}
				this.a = 3;
			}
		}
		else if (this.method == itwana.Method.Update)
		{
			if (this.axis == itwana.Axis.X)
			{
				this.y = base.gameObject.transform.localScale.y;
				this.z = base.gameObject.transform.localScale.z;
				this.hash.Add("x", this.x);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				this.a = 4;
			}
			else if (this.axis == itwana.Axis.Y)
			{
				this.x = base.gameObject.transform.localScale.x;
				this.z = base.gameObject.transform.localScale.z;
				this.hash.Add("y", this.y);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				this.a = 4;
			}
			else if (this.axis == itwana.Axis.Z)
			{
				this.x = base.gameObject.transform.localScale.x;
				this.y = base.gameObject.transform.localScale.y;
				this.hash.Add("z", this.z);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				this.a = 4;
			}
			else if (this.axis == itwana.Axis.XY)
			{
				this.z = base.gameObject.transform.localScale.z;
				this.hash.Add("x", this.x);
				this.hash.Add("y", this.y);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				this.a = 4;
			}
			else if (this.axis == itwana.Axis.XZ)
			{
				this.y = base.gameObject.transform.localScale.y;
				this.hash.Add("x", this.x);
				this.hash.Add("z", this.z);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				this.a = 4;
			}
			else if (this.axis == itwana.Axis.YZ)
			{
				this.x = base.gameObject.transform.localScale.x;
				this.hash.Add("y", this.y);
				this.hash.Add("z", this.z);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				this.a = 4;
			}
			else if (this.axis == itwana.Axis.XYZ)
			{
				this.hash.Add("x", this.x);
				this.hash.Add("y", this.y);
				this.hash.Add("z", this.z);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				this.a = 4;
			}
		}
		else if (this.method == itwana.Method.By)
		{
			if (this.axis == itwana.Axis.X)
			{
				this.y = base.gameObject.transform.localScale.y;
				this.z = base.gameObject.transform.localScale.z;
				this.hash.Add("x", this.x);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.ScaleBy(base.gameObject, this.hash);
				}
				this.a = 5;
			}
			else if (this.axis == itwana.Axis.Y)
			{
				this.x = base.gameObject.transform.localScale.x;
				this.z = base.gameObject.transform.localScale.z;
				this.hash.Add("y", this.y);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.ScaleBy(base.gameObject, this.hash);
				}
				this.a = 5;
			}
			else if (this.axis == itwana.Axis.Z)
			{
				this.x = base.gameObject.transform.localScale.x;
				this.y = base.gameObject.transform.localScale.y;
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.ScaleBy(base.gameObject, this.hash);
				}
				this.a = 5;
			}
			else if (this.axis == itwana.Axis.XY)
			{
				this.z = base.gameObject.transform.localScale.z;
				this.hash.Add("x", this.x);
				this.hash.Add("y", this.y);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.ScaleBy(base.gameObject, this.hash);
				}
				this.a = 5;
			}
			else if (this.axis == itwana.Axis.XZ)
			{
				this.y = base.gameObject.transform.localScale.y;
				this.hash.Add("x", this.x);
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.ScaleBy(base.gameObject, this.hash);
				}
				this.a = 5;
			}
			else if (this.axis == itwana.Axis.YZ)
			{
				this.x = base.gameObject.transform.localScale.x;
				this.hash.Add("y", this.y);
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.ScaleBy(base.gameObject, this.hash);
				}
				this.a = 5;
			}
			else if (this.axis == itwana.Axis.XYZ)
			{
				this.hash.Add("x", this.x);
				this.hash.Add("y", this.y);
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.ScaleBy(base.gameObject, this.hash);
				}
				this.a = 5;
			}
		}
		else if (this.method == itwana.Method.Punch)
		{
			if (this.axis == itwana.Axis.X)
			{
				this.y = base.gameObject.transform.localScale.y;
				this.z = base.gameObject.transform.localScale.z;
				this.hash.Add("x", this.x);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.PunchScale(base.gameObject, this.hash);
				}
				this.a = 6;
			}
			else if (this.axis == itwana.Axis.Y)
			{
				this.x = base.gameObject.transform.localScale.x;
				this.z = base.gameObject.transform.localScale.z;
				this.hash.Add("y", this.y);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.PunchScale(base.gameObject, this.hash);
				}
				this.a = 6;
			}
			else if (this.axis == itwana.Axis.Z)
			{
				this.x = base.gameObject.transform.localScale.x;
				this.y = base.gameObject.transform.localScale.y;
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.PunchScale(base.gameObject, this.hash);
				}
				this.a = 6;
			}
			else if (this.axis == itwana.Axis.XY)
			{
				this.z = base.gameObject.transform.localScale.z;
				this.hash.Add("x", this.x);
				this.hash.Add("y", this.y);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.PunchScale(base.gameObject, this.hash);
				}
				this.a = 6;
			}
			else if (this.axis == itwana.Axis.XZ)
			{
				this.y = base.gameObject.transform.localScale.y;
				this.hash.Add("x", this.x);
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.PunchScale(base.gameObject, this.hash);
				}
				this.a = 6;
			}
			else if (this.axis == itwana.Axis.YZ)
			{
				this.x = base.gameObject.transform.localScale.x;
				this.hash.Add("y", this.y);
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.PunchScale(base.gameObject, this.hash);
				}
				this.a = 6;
			}
			else if (this.axis == itwana.Axis.XYZ)
			{
				this.hash.Add("x", this.x);
				this.hash.Add("y", this.y);
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.PunchScale(base.gameObject, this.hash);
				}
				this.a = 6;
			}
		}
		else if (this.method == itwana.Method.Shake)
		{
			if (this.axis == itwana.Axis.X)
			{
				this.y = base.gameObject.transform.localScale.y;
				this.z = base.gameObject.transform.localScale.z;
				this.hash.Add("x", this.x);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.ShakeScale(base.gameObject, this.hash);
				}
				this.a = 7;
			}
			else if (this.axis == itwana.Axis.Y)
			{
				this.x = base.gameObject.transform.localScale.x;
				this.z = base.gameObject.transform.localScale.z;
				this.hash.Add("y", this.y);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.ShakeScale(base.gameObject, this.hash);
				}
				this.a = 7;
			}
			else if (this.axis == itwana.Axis.Z)
			{
				this.x = base.gameObject.transform.localScale.x;
				this.y = base.gameObject.transform.localScale.y;
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.ShakeScale(base.gameObject, this.hash);
				}
				this.a = 7;
			}
			else if (this.axis == itwana.Axis.XY)
			{
				this.z = base.gameObject.transform.localScale.z;
				this.hash.Add("x", this.x);
				this.hash.Add("y", this.y);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.ShakeScale(base.gameObject, this.hash);
				}
				this.a = 7;
			}
			else if (this.axis == itwana.Axis.XZ)
			{
				this.y = base.gameObject.transform.localScale.y;
				this.hash.Add("x", this.x);
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.ShakeScale(base.gameObject, this.hash);
				}
				this.a = 7;
			}
			else if (this.axis == itwana.Axis.YZ)
			{
				this.x = base.gameObject.transform.localScale.x;
				this.hash.Add("y", this.y);
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.ShakeScale(base.gameObject, this.hash);
				}
				this.a = 7;
			}
			else if (this.axis == itwana.Axis.XYZ)
			{
				this.hash.Add("x", this.x);
				this.hash.Add("y", this.y);
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.ShakeScale(base.gameObject, this.hash);
				}
				this.a = 7;
			}
		}
		else
		{
			UnityEngine.Debug.Log("there is no method in Type" + this.type);
		}
	}

	private void MoveMethods()
	{
		if (this.method == itwana.Method.To)
		{
			if (this.axis == itwana.Axis.X)
			{
				this.y = base.gameObject.transform.localPosition.y;
				this.z = base.gameObject.transform.localPosition.z;
				this.hash.Add("x", this.x);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.MoveTo(base.gameObject, this.hash);
				}
				this.a = 8;
			}
			else if (this.axis == itwana.Axis.Y)
			{
				this.x = base.gameObject.transform.localPosition.x;
				this.z = base.gameObject.transform.localPosition.z;
				this.hash.Add("y", this.y);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.MoveTo(base.gameObject, this.hash);
				}
				this.a = 8;
			}
			else if (this.axis == itwana.Axis.Z)
			{
				this.x = base.gameObject.transform.localPosition.x;
				this.y = base.gameObject.transform.localPosition.y;
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.MoveTo(base.gameObject, this.hash);
				}
				this.a = 8;
			}
			else if (this.axis == itwana.Axis.XY)
			{
				this.z = base.gameObject.transform.localPosition.z;
				this.hash.Add("x", this.x);
				this.hash.Add("y", this.y);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.MoveTo(base.gameObject, this.hash);
				}
				this.a = 8;
			}
			else if (this.axis == itwana.Axis.XZ)
			{
				this.y = base.gameObject.transform.localPosition.y;
				this.hash.Add("x", this.x);
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.MoveTo(base.gameObject, this.hash);
				}
				this.a = 8;
			}
			else if (this.axis == itwana.Axis.YZ)
			{
				this.x = base.gameObject.transform.localPosition.x;
				this.hash.Add("y", this.y);
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.MoveTo(base.gameObject, this.hash);
				}
				this.a = 8;
			}
			else if (this.axis == itwana.Axis.XYZ)
			{
				this.hash.Add("x", this.x);
				this.hash.Add("y", this.y);
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.MoveTo(base.gameObject, this.hash);
				}
				this.a = 8;
			}
			else if (this.axis == itwana.Axis.Gameobject)
			{
				this.hash.Add("position", this.Location.transform.position);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.MoveTo(base.gameObject, this.hash);
				}
				this.a = 8;
			}
		}
		else if (this.method == itwana.Method.From)
		{
			if (this.axis == itwana.Axis.X)
			{
				this.y = base.gameObject.transform.localPosition.y;
				this.z = base.gameObject.transform.localPosition.z;
				this.hash.Add("x", this.x);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.MoveFrom(base.gameObject, this.hash);
				}
				this.a = 9;
			}
			else if (this.axis == itwana.Axis.Y)
			{
				this.x = base.gameObject.transform.localPosition.x;
				this.z = base.gameObject.transform.localPosition.z;
				this.hash.Add("y", this.y);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.MoveFrom(base.gameObject, this.hash);
				}
				this.a = 9;
			}
			else if (this.axis == itwana.Axis.Z)
			{
				this.x = base.gameObject.transform.localPosition.x;
				this.y = base.gameObject.transform.localPosition.y;
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.MoveFrom(base.gameObject, this.hash);
				}
				this.a = 9;
			}
			else if (this.axis == itwana.Axis.XY)
			{
				this.z = base.gameObject.transform.localPosition.z;
				this.hash.Add("x", this.x);
				this.hash.Add("y", this.y);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.MoveFrom(base.gameObject, this.hash);
				}
				this.a = 9;
			}
			else if (this.axis == itwana.Axis.XZ)
			{
				this.y = base.gameObject.transform.localPosition.y;
				this.hash.Add("x", this.x);
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.MoveFrom(base.gameObject, this.hash);
				}
				this.a = 9;
			}
			else if (this.axis == itwana.Axis.YZ)
			{
				this.x = base.gameObject.transform.localPosition.x;
				this.hash.Add("y", this.y);
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.MoveFrom(base.gameObject, this.hash);
				}
				this.a = 9;
			}
			else if (this.axis == itwana.Axis.XYZ)
			{
				this.hash.Add("x", this.x);
				this.hash.Add("y", this.y);
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.MoveFrom(base.gameObject, this.hash);
				}
				this.a = 9;
			}
			else if (this.axis == itwana.Axis.Gameobject)
			{
				this.hash.Add("position", this.Location.transform.position);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.MoveFrom(base.gameObject, this.hash);
				}
				this.a = 9;
			}
		}
		else if (this.method == itwana.Method.Add)
		{
			if (this.axis == itwana.Axis.X)
			{
				this.y = base.gameObject.transform.localPosition.y;
				this.z = base.gameObject.transform.localPosition.z;
				this.hash.Add("x", this.x);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.MoveAdd(base.gameObject, this.hash);
				}
				this.a = 10;
			}
			else if (this.axis == itwana.Axis.Y)
			{
				this.x = base.gameObject.transform.localPosition.x;
				this.z = base.gameObject.transform.localPosition.z;
				this.hash.Add("y", this.y);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.MoveAdd(base.gameObject, this.hash);
				}
				this.a = 10;
			}
			else if (this.axis == itwana.Axis.Z)
			{
				this.x = base.gameObject.transform.localPosition.x;
				this.y = base.gameObject.transform.localPosition.y;
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.MoveAdd(base.gameObject, this.hash);
				}
				this.a = 10;
			}
			else if (this.axis == itwana.Axis.XY)
			{
				this.z = base.gameObject.transform.localPosition.z;
				this.hash.Add("x", this.x);
				this.hash.Add("y", this.y);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.MoveAdd(base.gameObject, this.hash);
				}
				this.a = 10;
			}
			else if (this.axis == itwana.Axis.XZ)
			{
				this.y = base.gameObject.transform.localPosition.y;
				this.hash.Add("x", this.x);
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.MoveAdd(base.gameObject, this.hash);
				}
				this.a = 10;
			}
			else if (this.axis == itwana.Axis.YZ)
			{
				this.x = base.gameObject.transform.localPosition.x;
				this.hash.Add("y", this.y);
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.MoveAdd(base.gameObject, this.hash);
				}
				this.a = 10;
			}
			else if (this.axis == itwana.Axis.XYZ)
			{
				this.hash.Add("x", this.x);
				this.hash.Add("y", this.y);
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.MoveAdd(base.gameObject, this.hash);
				}
				this.a = 10;
			}
		}
		else if (this.method == itwana.Method.Update)
		{
			if (this.axis == itwana.Axis.X)
			{
				this.y = base.gameObject.transform.localPosition.y;
				this.z = base.gameObject.transform.localPosition.z;
				this.hash.Add("x", this.x);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				this.a = 11;
			}
			else if (this.axis == itwana.Axis.Y)
			{
				this.x = base.gameObject.transform.localPosition.x;
				this.z = base.gameObject.transform.localPosition.z;
				this.hash.Add("y", this.y);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				this.a = 11;
			}
			else if (this.axis == itwana.Axis.Z)
			{
				this.x = base.gameObject.transform.localPosition.x;
				this.y = base.gameObject.transform.localPosition.y;
				this.hash.Add("z", this.z);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				this.a = 11;
			}
			else if (this.axis == itwana.Axis.XY)
			{
				this.z = base.gameObject.transform.localPosition.z;
				this.hash.Add("x", this.x);
				this.hash.Add("y", this.y);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				this.a = 11;
			}
			else if (this.axis == itwana.Axis.XZ)
			{
				this.y = base.gameObject.transform.localPosition.y;
				this.hash.Add("x", this.x);
				this.hash.Add("z", this.z);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				this.a = 11;
			}
			else if (this.axis == itwana.Axis.YZ)
			{
				this.x = base.gameObject.transform.localPosition.x;
				this.hash.Add("y", this.y);
				this.hash.Add("z", this.z);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				this.a = 11;
			}
			else if (this.axis == itwana.Axis.XYZ)
			{
				this.hash.Add("x", this.x);
				this.hash.Add("y", this.y);
				this.hash.Add("z", this.z);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				this.a = 11;
			}
			else if (this.axis == itwana.Axis.Gameobject)
			{
				this.hash.Add("position", this.Location.transform.position);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				this.a = 11;
			}
		}
		else if (this.method == itwana.Method.By)
		{
			if (this.axis == itwana.Axis.X)
			{
				this.y = base.gameObject.transform.localPosition.y;
				this.z = base.gameObject.transform.localPosition.z;
				this.hash.Add("x", this.x);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.MoveBy(base.gameObject, this.hash);
				}
				this.a = 12;
			}
			else if (this.axis == itwana.Axis.Y)
			{
				this.x = base.gameObject.transform.localPosition.x;
				this.z = base.gameObject.transform.localPosition.z;
				this.hash.Add("y", this.y);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.MoveBy(base.gameObject, this.hash);
				}
				this.a = 12;
			}
			else if (this.axis == itwana.Axis.Z)
			{
				this.x = base.gameObject.transform.localPosition.x;
				this.y = base.gameObject.transform.localPosition.y;
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.MoveBy(base.gameObject, this.hash);
				}
				this.a = 12;
			}
			else if (this.axis == itwana.Axis.XY)
			{
				this.z = base.gameObject.transform.localPosition.z;
				this.hash.Add("x", this.x);
				this.hash.Add("y", this.y);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.MoveBy(base.gameObject, this.hash);
				}
				this.a = 12;
			}
			else if (this.axis == itwana.Axis.XZ)
			{
				this.y = base.gameObject.transform.localPosition.y;
				this.hash.Add("x", this.x);
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.MoveBy(base.gameObject, this.hash);
				}
				this.a = 12;
			}
			else if (this.axis == itwana.Axis.YZ)
			{
				this.x = base.gameObject.transform.localPosition.x;
				this.hash.Add("y", this.y);
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.MoveBy(base.gameObject, this.hash);
				}
				this.a = 12;
			}
			else if (this.axis == itwana.Axis.XYZ)
			{
				this.hash.Add("x", this.x);
				this.hash.Add("y", this.y);
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.MoveBy(base.gameObject, this.hash);
				}
				this.a = 12;
			}
		}
		else if (this.method == itwana.Method.Punch)
		{
			if (this.axis == itwana.Axis.X)
			{
				this.y = base.gameObject.transform.localPosition.y;
				this.z = base.gameObject.transform.localPosition.z;
				this.hash.Add("x", this.x);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.PunchPosition(base.gameObject, this.hash);
				}
				this.a = 13;
			}
			else if (this.axis == itwana.Axis.Y)
			{
				this.x = base.gameObject.transform.localPosition.x;
				this.z = base.gameObject.transform.localPosition.z;
				this.hash.Add("y", this.y);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.PunchPosition(base.gameObject, this.hash);
				}
				this.a = 13;
			}
			else if (this.axis == itwana.Axis.Z)
			{
				this.x = base.gameObject.transform.localPosition.x;
				this.y = base.gameObject.transform.localPosition.y;
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.PunchPosition(base.gameObject, this.hash);
				}
				this.a = 13;
			}
			else if (this.axis == itwana.Axis.XY)
			{
				this.z = base.gameObject.transform.localPosition.z;
				this.hash.Add("x", this.x);
				this.hash.Add("y", this.y);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.PunchPosition(base.gameObject, this.hash);
				}
				this.a = 13;
			}
			else if (this.axis == itwana.Axis.XZ)
			{
				this.y = base.gameObject.transform.localPosition.y;
				this.hash.Add("x", this.x);
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.PunchPosition(base.gameObject, this.hash);
				}
				this.a = 13;
			}
			else if (this.axis == itwana.Axis.YZ)
			{
				this.x = base.gameObject.transform.localPosition.x;
				this.hash.Add("y", this.y);
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.PunchPosition(base.gameObject, this.hash);
				}
				this.a = 13;
			}
			else if (this.axis == itwana.Axis.XYZ)
			{
				this.hash.Add("x", this.x);
				this.hash.Add("y", this.y);
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.PunchPosition(base.gameObject, this.hash);
				}
				this.a = 13;
			}
		}
		else if (this.method == itwana.Method.Shake)
		{
			if (this.axis == itwana.Axis.X)
			{
				this.y = base.gameObject.transform.localPosition.y;
				this.z = base.gameObject.transform.localPosition.z;
				this.hash.Add("x", this.x);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.ShakePosition(base.gameObject, this.hash);
				}
				this.a = 14;
			}
			else if (this.axis == itwana.Axis.Y)
			{
				this.x = base.gameObject.transform.localPosition.x;
				this.z = base.gameObject.transform.localPosition.z;
				this.hash.Add("y", this.y);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.ShakePosition(base.gameObject, this.hash);
				}
				this.a = 14;
			}
			else if (this.axis == itwana.Axis.Z)
			{
				this.x = base.gameObject.transform.localPosition.x;
				this.y = base.gameObject.transform.localPosition.y;
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.ShakePosition(base.gameObject, this.hash);
				}
				this.a = 14;
			}
			else if (this.axis == itwana.Axis.XY)
			{
				this.z = base.gameObject.transform.localPosition.z;
				this.hash.Add("x", this.x);
				this.hash.Add("y", this.y);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.ShakePosition(base.gameObject, this.hash);
				}
				this.a = 14;
			}
			else if (this.axis == itwana.Axis.XZ)
			{
				this.y = base.gameObject.transform.localPosition.y;
				this.hash.Add("x", this.x);
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.ShakePosition(base.gameObject, this.hash);
				}
				this.a = 14;
			}
			else if (this.axis == itwana.Axis.YZ)
			{
				this.x = base.gameObject.transform.localPosition.x;
				this.hash.Add("y", this.y);
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.ShakePosition(base.gameObject, this.hash);
				}
				this.a = 14;
			}
			else if (this.axis == itwana.Axis.XYZ)
			{
				this.hash.Add("x", this.x);
				this.hash.Add("y", this.y);
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.ShakePosition(base.gameObject, this.hash);
				}
				this.a = 14;
			}
		}
		else
		{
			UnityEngine.Debug.Log("there is no method in Type" + this.type);
		}
	}

	private void RotateMethods()
	{
		if (this.method == itwana.Method.To)
		{
			if (this.axis == itwana.Axis.X)
			{
				this.y = base.gameObject.transform.localRotation.y;
				this.z = base.gameObject.transform.localRotation.z;
				this.hash.Add("x", this.x);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.RotateTo(base.gameObject, this.hash);
				}
				this.a = 15;
			}
			else if (this.axis == itwana.Axis.Y)
			{
				this.x = base.gameObject.transform.localRotation.x;
				this.z = base.gameObject.transform.localRotation.z;
				this.hash.Add("y", this.y);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.RotateTo(base.gameObject, this.hash);
				}
				this.a = 15;
			}
			else if (this.axis == itwana.Axis.Z)
			{
				this.x = base.gameObject.transform.localRotation.x;
				this.y = base.gameObject.transform.localRotation.y;
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.RotateTo(base.gameObject, this.hash);
				}
				this.a = 15;
			}
			else if (this.axis == itwana.Axis.XY)
			{
				this.z = base.gameObject.transform.localRotation.z;
				this.hash.Add("x", this.x);
				this.hash.Add("y", this.y);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.RotateTo(base.gameObject, this.hash);
				}
				this.a = 15;
			}
			else if (this.axis == itwana.Axis.XZ)
			{
				this.y = base.gameObject.transform.localRotation.y;
				this.hash.Add("x", this.x);
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.RotateTo(base.gameObject, this.hash);
				}
				this.a = 15;
			}
			else if (this.axis == itwana.Axis.YZ)
			{
				this.x = base.gameObject.transform.localRotation.x;
				this.hash.Add("y", this.y);
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.RotateTo(base.gameObject, this.hash);
				}
				this.a = 15;
			}
			else if (this.axis == itwana.Axis.XYZ)
			{
				this.hash.Add("x", this.x);
				this.hash.Add("y", this.y);
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.RotateTo(base.gameObject, this.hash);
				}
				this.a = 15;
			}
		}
		else if (this.method == itwana.Method.From)
		{
			if (this.axis == itwana.Axis.X)
			{
				this.y = base.gameObject.transform.localRotation.y;
				this.z = base.gameObject.transform.localRotation.z;
				this.hash.Add("x", this.x);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.RotateFrom(base.gameObject, this.hash);
				}
				this.a = 16;
			}
			else if (this.axis == itwana.Axis.Y)
			{
				this.x = base.gameObject.transform.localRotation.x;
				this.z = base.gameObject.transform.localRotation.z;
				this.hash.Add("y", this.y);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.RotateFrom(base.gameObject, this.hash);
				}
				this.a = 16;
			}
			else if (this.axis == itwana.Axis.Z)
			{
				this.x = base.gameObject.transform.localRotation.x;
				this.y = base.gameObject.transform.localRotation.y;
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.RotateFrom(base.gameObject, this.hash);
				}
				this.a = 16;
			}
			else if (this.axis == itwana.Axis.XY)
			{
				this.z = base.gameObject.transform.localRotation.z;
				this.hash.Add("x", this.x);
				this.hash.Add("y", this.y);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.RotateFrom(base.gameObject, this.hash);
				}
				this.a = 16;
			}
			else if (this.axis == itwana.Axis.XZ)
			{
				this.y = base.gameObject.transform.localRotation.y;
				this.hash.Add("x", this.x);
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.RotateFrom(base.gameObject, this.hash);
				}
				this.a = 16;
			}
			else if (this.axis == itwana.Axis.YZ)
			{
				this.x = base.gameObject.transform.localRotation.x;
				this.hash.Add("y", this.y);
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.RotateFrom(base.gameObject, this.hash);
				}
				this.a = 16;
			}
			else if (this.axis == itwana.Axis.XYZ)
			{
				this.hash.Add("x", this.x);
				this.hash.Add("y", this.y);
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.RotateFrom(base.gameObject, this.hash);
				}
				this.a = 16;
			}
		}
		else if (this.method == itwana.Method.Add)
		{
			if (this.axis == itwana.Axis.X)
			{
				this.y = base.gameObject.transform.localRotation.y;
				this.z = base.gameObject.transform.localRotation.z;
				this.hash.Add("x", this.x);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.RotateAdd(base.gameObject, this.hash);
				}
				this.a = 17;
			}
			else if (this.axis == itwana.Axis.Y)
			{
				this.x = base.gameObject.transform.localRotation.x;
				this.z = base.gameObject.transform.localRotation.z;
				this.hash.Add("y", this.y);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.RotateAdd(base.gameObject, this.hash);
				}
				this.a = 17;
			}
			else if (this.axis == itwana.Axis.Z)
			{
				this.x = base.gameObject.transform.localRotation.x;
				this.y = base.gameObject.transform.localRotation.y;
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.RotateAdd(base.gameObject, this.hash);
				}
				this.a = 17;
			}
			else if (this.axis == itwana.Axis.XY)
			{
				this.z = base.gameObject.transform.localRotation.z;
				this.hash.Add("x", this.x);
				this.hash.Add("y", this.y);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.RotateAdd(base.gameObject, this.hash);
				}
				this.a = 17;
			}
			else if (this.axis == itwana.Axis.XZ)
			{
				this.y = base.gameObject.transform.localRotation.y;
				this.hash.Add("x", this.x);
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.RotateAdd(base.gameObject, this.hash);
				}
				this.a = 17;
			}
			else if (this.axis == itwana.Axis.YZ)
			{
				this.x = base.gameObject.transform.localRotation.x;
				this.hash.Add("y", this.y);
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.RotateAdd(base.gameObject, this.hash);
				}
				this.a = 17;
			}
			else if (this.axis == itwana.Axis.XYZ)
			{
				this.hash.Add("x", this.x);
				this.hash.Add("y", this.y);
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.RotateAdd(base.gameObject, this.hash);
				}
				this.a = 17;
			}
		}
		else if (this.method == itwana.Method.Update)
		{
			if (this.axis == itwana.Axis.X)
			{
				this.y = base.gameObject.transform.localRotation.y;
				this.z = base.gameObject.transform.localRotation.z;
				this.hash.Add("x", this.x);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				this.a = 18;
			}
			else if (this.axis == itwana.Axis.Y)
			{
				this.x = base.gameObject.transform.localRotation.x;
				this.z = base.gameObject.transform.localRotation.z;
				this.hash.Add("y", this.y);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				this.a = 18;
			}
			else if (this.axis == itwana.Axis.Z)
			{
				this.x = base.gameObject.transform.localRotation.x;
				this.y = base.gameObject.transform.localRotation.y;
				this.hash.Add("z", this.z);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				this.a = 18;
			}
			else if (this.axis == itwana.Axis.XY)
			{
				this.z = base.gameObject.transform.localRotation.z;
				this.hash.Add("x", this.x);
				this.hash.Add("y", this.y);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				this.a = 18;
			}
			else if (this.axis == itwana.Axis.XZ)
			{
				this.y = base.gameObject.transform.localRotation.y;
				this.hash.Add("x", this.x);
				this.hash.Add("z", this.z);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				this.a = 18;
			}
			else if (this.axis == itwana.Axis.YZ)
			{
				this.x = base.gameObject.transform.localRotation.x;
				this.hash.Add("y", this.y);
				this.hash.Add("z", this.z);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				this.a = 18;
			}
			else if (this.axis == itwana.Axis.XYZ)
			{
				this.hash.Add("x", this.x);
				this.hash.Add("y", this.y);
				this.hash.Add("z", this.z);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				this.a = 18;
			}
		}
		else if (this.method == itwana.Method.By)
		{
			if (this.axis == itwana.Axis.X)
			{
				this.y = base.gameObject.transform.localRotation.y;
				this.z = base.gameObject.transform.localRotation.z;
				this.hash.Add("x", this.x);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.RotateBy(base.gameObject, this.hash);
				}
				this.a = 19;
			}
			else if (this.axis == itwana.Axis.Y)
			{
				this.x = base.gameObject.transform.localRotation.x;
				this.z = base.gameObject.transform.localRotation.z;
				this.hash.Add("y", this.y);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.RotateBy(base.gameObject, this.hash);
				}
				this.a = 19;
			}
			else if (this.axis == itwana.Axis.Z)
			{
				this.x = base.gameObject.transform.localRotation.x;
				this.y = base.gameObject.transform.localRotation.y;
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.RotateBy(base.gameObject, this.hash);
				}
				this.a = 19;
			}
			else if (this.axis == itwana.Axis.XY)
			{
				this.z = base.gameObject.transform.localRotation.z;
				this.hash.Add("x", this.x);
				this.hash.Add("y", this.y);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.RotateBy(base.gameObject, this.hash);
				}
				this.a = 19;
			}
			else if (this.axis == itwana.Axis.XZ)
			{
				this.y = base.gameObject.transform.localRotation.y;
				this.hash.Add("x", this.x);
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.RotateBy(base.gameObject, this.hash);
				}
				this.a = 19;
			}
			else if (this.axis == itwana.Axis.YZ)
			{
				this.x = base.gameObject.transform.localRotation.x;
				this.hash.Add("y", this.y);
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.RotateBy(base.gameObject, this.hash);
				}
				this.a = 19;
			}
			else if (this.axis == itwana.Axis.XYZ)
			{
				this.hash.Add("x", this.x);
				this.hash.Add("y", this.y);
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.RotateBy(base.gameObject, this.hash);
				}
				this.a = 19;
			}
		}
		else if (this.method == itwana.Method.Punch)
		{
			if (this.axis == itwana.Axis.X)
			{
				this.y = base.gameObject.transform.localRotation.y;
				this.z = base.gameObject.transform.localRotation.z;
				this.hash.Add("x", this.x);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.PunchRotation(base.gameObject, this.hash);
				}
				this.a = 20;
			}
			else if (this.axis == itwana.Axis.Y)
			{
				this.x = base.gameObject.transform.localRotation.x;
				this.z = base.gameObject.transform.localRotation.z;
				this.hash.Add("y", this.y);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.PunchRotation(base.gameObject, this.hash);
				}
				this.a = 20;
			}
			else if (this.axis == itwana.Axis.Z)
			{
				this.x = base.gameObject.transform.localRotation.x;
				this.y = base.gameObject.transform.localRotation.y;
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.PunchRotation(base.gameObject, this.hash);
				}
				this.a = 20;
			}
			else if (this.axis == itwana.Axis.XY)
			{
				this.z = base.gameObject.transform.localRotation.z;
				this.hash.Add("x", this.x);
				this.hash.Add("y", this.y);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.PunchRotation(base.gameObject, this.hash);
				}
				this.a = 20;
			}
			else if (this.axis == itwana.Axis.XZ)
			{
				this.y = base.gameObject.transform.localRotation.y;
				this.hash.Add("x", this.x);
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.PunchRotation(base.gameObject, this.hash);
				}
				this.a = 20;
			}
			else if (this.axis == itwana.Axis.YZ)
			{
				this.x = base.gameObject.transform.localRotation.x;
				this.hash.Add("y", this.y);
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.PunchRotation(base.gameObject, this.hash);
				}
				this.a = 20;
			}
			else if (this.axis == itwana.Axis.XYZ)
			{
				this.hash.Add("x", this.x);
				this.hash.Add("y", this.y);
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.PunchRotation(base.gameObject, this.hash);
				}
				this.a = 20;
			}
		}
		else if (this.method == itwana.Method.Shake)
		{
			if (this.axis == itwana.Axis.X)
			{
				this.y = base.gameObject.transform.localRotation.y;
				this.z = base.gameObject.transform.localRotation.z;
				this.hash.Add("x", this.x);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.ShakeRotation(base.gameObject, this.hash);
				}
				this.a = 21;
			}
			else if (this.axis == itwana.Axis.Y)
			{
				this.hash.Add("y", this.y);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.ShakeRotation(base.gameObject, this.hash);
				}
				this.a = 21;
			}
			else if (this.axis == itwana.Axis.Z)
			{
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.ShakeRotation(base.gameObject, this.hash);
				}
				this.a = 21;
			}
			else if (this.axis == itwana.Axis.XY)
			{
				this.hash.Add("x", this.x);
				this.hash.Add("y", this.y);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.ShakeRotation(base.gameObject, this.hash);
				}
				this.a = 21;
			}
			else if (this.axis == itwana.Axis.XZ)
			{
				this.hash.Add("x", this.x);
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.ShakeRotation(base.gameObject, this.hash);
				}
				this.a = 21;
			}
			else if (this.axis == itwana.Axis.YZ)
			{
				this.hash.Add("y", this.y);
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.ShakeRotation(base.gameObject, this.hash);
				}
				this.a = 21;
			}
			else if (this.axis == itwana.Axis.XYZ)
			{
				this.hash.Add("x", this.x);
				this.hash.Add("y", this.y);
				this.hash.Add("z", this.z);
				this.hash.Add("EaseType", string.Empty + this.easeType);
				this.hash.Add("LoopType", string.Empty + this.loopType);
				this.hash.Add("time", this.time);
				this.hash.Add("delay", this.delay);
				if (!this.Onclick)
				{
					iTween.ShakeRotation(base.gameObject, this.hash);
				}
				this.a = 21;
			}
		}
		else
		{
			UnityEngine.Debug.Log("there is no method in Type" + this.type);
		}
	}

	public itwana.Type type;

	public itwana.Method method;

	public itwana.Axis axis;

	public float x;

	public float y;

	public float z;

	public GameObject Location;

	public itwana.EaseType easeType;

	public float time;

	public float delay;

	public itwana.LoopType loopType;

	public bool Onclick;

	public bool repeat;

	public AudioClip clip;

	public float pitch;

	public float volume;

	public string pathName;

	private int a;

	private bool Onclickhelp;

	private Hashtable hash = new Hashtable();

	private int b = 1;

	private Vector3 pos;

	private Vector3 rot;

	private Vector3 scal;

	private iTween[] itw;

	private GameObject gb;

	private bool isActive;

	private bool isFalse;

	public enum Axis
	{
		None,
		X,
		Y,
		Z,
		XY,
		XZ,
		YZ,
		XYZ,
		Gameobject
	}

	public enum Type
	{
		None,
		Scale,
		Move,
		Rotate,
		Stab,
		FollowPath,
		Audio
	}

	public enum Method
	{
		None,
		To,
		From,
		Add,
		Update,
		By,
		Punch,
		Shake
	}

	public enum EaseType
	{
		easeInQuad,
		easeOutQuad,
		easeInOutQuad,
		easeInCubic,
		easeOutCubic,
		easeInOutCubic,
		easeInQuart,
		easeOutQuart,
		easeInOutQuart,
		easeInQuint,
		easeOutQuint,
		easeInOutQuint,
		easeInSine,
		easeOutSine,
		easeInOutSine,
		easeInExpo,
		easeOutExpo,
		easeInOutExpo,
		easeInCirc,
		easeOutCirc,
		easeInOutCirc,
		linear,
		spring,
		easeInBounce,
		easeOutBounce,
		easeInOutBounce,
		easeInBack,
		easeOutBack,
		easeInOutBack,
		easeInElastic,
		easeOutElastic,
		easeInOutElastic,
		punch
	}

	public enum LoopType
	{
		none,
		loop,
		pingPong
	}
}
