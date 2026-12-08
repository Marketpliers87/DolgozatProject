using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;

namespace DolgozatProject
{
    [TestFixture]
    internal class DolgozatTest
    {
            Dolgozat dolgozat;

            [SetUp]
            public void SetUp()
            {
                dolgozat = new Dolgozat();
            }
        }
    }
