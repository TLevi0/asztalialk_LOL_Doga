using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tests
{
    [TestClass()]
    public class HosTests
    {
        [TestMethod]
        public void ArmorTest1 ()
        {
            Hos h= new Hos("Parzival;a mágányos Hős;Fighter;530,8;350;30");

            Assert.AreEqual(230, h.ArmorLevel(10));
        }

        [TestMethod]
        public void ArmorTest2()
        {
            Hos h= new Hos("Parzival;a mágányos Hős;Fighter;530,8;350;30");
            Assert.AreEqual(50, h.ArmorLevel(1));


        }

        [TestMethod]
        public void ArmorTest3 ()
        {
            Hos h = new Hos ("Parzival;a mágányos Hős;Fighter;530,8;350;30");
            Assert.AreEqual(130, h.ArmorLevel(5));

        }

        [TestMethod]
        public void ArmorTest4()
        {
            Hos h= new Hos ("Parzival;a mágányos Hős;Fighter;530,8;350;30");
            Assert.AreEqual (390, h.ArmorLevel(18));
        }
    }
}