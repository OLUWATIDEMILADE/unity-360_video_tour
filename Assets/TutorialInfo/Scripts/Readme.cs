<<<<<<< HEAD
﻿using System;
=======
using System;
>>>>>>> 7a40049392de2cd2c09f23f442e999d43839c61e
using UnityEngine;

public class Readme : ScriptableObject
{
    public Texture2D icon;
    public string title;
    public Section[] sections;
    public bool loadedLayout;

    [Serializable]
    public class Section
    {
        public string heading, text, linkText, url;
    }
}
