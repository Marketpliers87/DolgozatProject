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

        [Test]
        public void PontFelveszJo()
        {
            dolgozat.PontFelvesz(75);
            Assert.That(dolgozat.pontok[0], Is.EqualTo(75));
            Assert.That(dolgozat.pontok, Has.Count.EqualTo(1));
        }

        [Test]
        public void PontFelveszHiany()
        {
            dolgozat.PontFelvesz(-1);
            Assert.That(dolgozat.pontok[0], Is.EqualTo(-1));
        }

        public void PontFelveszaLow()
        {

        }

        public void PontFelveszHigh()
        {

        }

        public void MindenkiirtTrue()
        {

        }

        public void MindenkiirtFalse()
        {

        }

        public void MindenkiirtUres()
        {

        }

        public void BukasCount()
        {

        }

        public void ElegsegesCount()
        {

        }

        public void KozepesCount()
        {

        }

        public void JoCount()
        {

        }

        public void JelesCount()
        {

        }

        public void GyanusTrue()
        {

        }

        public void GyanusFalse()
        {

        }

        public void GyanusInvalidParam()
        {

        }

        public void ErvenytelenTrue()
        {

        }

        public void ErvenytelenFalse()
        {

        }

        public void ErvenytelenUres()
        {
        
        }
    }
}
