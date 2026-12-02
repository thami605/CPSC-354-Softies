/**********************************************************************
 * Author/Editor:  Ryan Goodrich (rygo6 on GitHub)
 * Creation Date:  December 1, 2026
 * Project:        https://github.com/rygo6/CardExample-Unity
 * Filename:       Singleton.cs
 * Purpose:        Parent class for singleton classes in the project.
 **********************************************************************/
using UnityEngine;
using System.Collections;

public class Singleton<T> : MonoBehaviour where T : MonoBehaviour
{
	static public T Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = (T)GameObject.FindObjectOfType(typeof(T));
				if (_instance == null)
				{
					GameObject gameObject = new GameObject(typeof(T).ToString());
					_instance = (T)gameObject.AddComponent(typeof(T));
				}
			}
			return _instance;
		}
	}
	static private T _instance;
}