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

        [Test]
        public void PontFelveszaLow()
        {
            Assert.That(() => dolgozat.PontFelvesz(-2), Throws.TypeOf<ArgumentException>());
        }

        [Test]
        public void PontFelveszHigh()
        {
            Assert.That(() => dolgozat.PontFelvesz(101), Throws.TypeOf<ArgumentException>());
        }

        [Test]
        public void MindenkiirtTrue()
        {
            dolgozat.PontFelvesz(50);
            dolgozat.PontFelvesz(90);
            Assert.That(dolgozat.MindenkiMegirta(), Is.True);
        }

        [Test]
        public void MindenkiirtFalse()
        {
            dolgozat.PontFelvesz(40);
            dolgozat.PontFelvesz(75);
            dolgozat.PontFelvesz(80);
            dolgozat.PontFelvesz(-1);
            Assert.That(dolgozat.MindenkiMegirta(), Is.False);
        }

        [Test]
        public void MindenkiirtUres()
        {
            Assert.That(dolgozat.MindenkiMegirta(), Is.False);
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
