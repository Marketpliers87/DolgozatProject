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

        [Test]
        public void BukasCount()
        {
            dolgozat.PontFelvesz(45);
            dolgozat.PontFelvesz(10);
            dolgozat.PontFelvesz(60);
            dolgozat.PontFelvesz(39);
            Assert.That(dolgozat.Bukas, Is.EqualTo(3));
        }

        [Test]
        public void ElegsegesCount()
        {
            dolgozat.PontFelvesz(55);
            dolgozat.PontFelvesz(80);
            dolgozat.PontFelvesz(59);
            dolgozat.PontFelvesz(53);
            Assert.That(dolgozat.Elegseges, Is.EqualTo(3));
        }

        [Test]
        public void KozepesCount()
        {
            dolgozat.PontFelvesz(67);
            dolgozat.PontFelvesz(30);
            Assert.That(dolgozat.Kozepes, Is.EqualTo(1));
        }

        [Test]
        public void JoCount()
        {
            dolgozat.PontFelvesz(99);
            dolgozat.PontFelvesz(76);
            Assert.That(dolgozat.Jo, Is.EqualTo(1));
        }

        [Test]
        public void JelesCount()
        {
            dolgozat.PontFelvesz(80);
            dolgozat.PontFelvesz(82);
            Assert.That(dolgozat.Jeles, Is.EqualTo(1));
        }

        [Test]
        public void GyanusTrue()
        {
            dolgozat.PontFelvesz(90);
            dolgozat.PontFelvesz(95);
            Assert.That(dolgozat.Gyanus(1), Is.True);
        }

        [Test]
        public void GyanusFalse()
        {
            dolgozat.PontFelvesz(90);
            Assert.That(dolgozat.Gyanus(1), Is.False);
        }

        [Test]
        public void GyanusInvalidParam()
        {
            Assert.That(() => dolgozat.Gyanus(-1), Throws.TypeOf<ArgumentException>());
        }

        [Test]
        public void ErvenytelenTrue()
        {
            dolgozat.PontFelvesz(-1);
            dolgozat.PontFelvesz(-1);
            dolgozat.PontFelvesz(80);
            Assert.That(dolgozat.Ervenytelen, Is.True);
        }

        [Test]
        public void ErvenytelenFalse()
        {
            dolgozat.PontFelvesz(-1);
            dolgozat.PontFelvesz(50);
            dolgozat.PontFelvesz(80);
            Assert.That(dolgozat.Ervenytelen, Is.False);
        }

        [Test]
        public void ErvenytelenUres()
        {
            Assert.That(dolgozat.Ervenytelen, Is.False);
        }
    }
}
