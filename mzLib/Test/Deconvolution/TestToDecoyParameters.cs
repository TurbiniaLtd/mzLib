using System;
using Chemistry;
using MassSpectrometry;
using NUnit.Framework;

namespace Test
{
    /// <summary>
    /// Tests for <see cref="DeconvolutionParameters.ToDecoyParameters"/> and its
    /// implementation in each concrete parameter class.
    ///
    /// The critical behaviours being tested are:
    ///   1. The returned object is a distinct instance of the same concrete type.
    ///   2. All user-configured properties are copied to the decoy instance.
    ///   3. The decoy instance has <see cref="DeconvolutionParameters.ExpectedIsotopeSpacing"/>
    ///      set to <see cref="DecoyAveragine.DefaultDecoyIsotopeSpacing"/> (0.9444 Da).
    ///   4. The original parameters object is not modified.
    ///   5. Repeated calls to ToDecoyParameters() return the same cached instance.
    /// </summary>
    [TestFixture]
    public class TestToDecoyParameters
    {
        // ══════════════════════════════════════════════════════════════════════
        // ClassicDeconvolutionParameters
        // ══════════════════════════════════════════════════════════════════════

        [Test]
        public void Classic_ToDecoyParameters_ReturnsDifferentObjectReference()
        {
            var original = new ClassicDeconvolutionParameters(1, 12, 4.0, 3.0);
            var decoy = original.ToDecoyParameters();

            Assert.That(decoy, Is.Not.SameAs(original));
        }

        [Test]
        public void Classic_ToDecoyParameters_ReturnsSameConcreteType()
        {
            var original = new ClassicDeconvolutionParameters(1, 12, 4.0, 3.0);
            var decoy = original.ToDecoyParameters();

            Assert.That(decoy, Is.InstanceOf<ClassicDeconvolutionParameters>());
        }

        [Test]
        public void Classic_ToDecoyParameters_CopiesAllProperties()
        {
            var original = new ClassicDeconvolutionParameters(
                minCharge: 2,
                maxCharge: 15,
                deconPpm: 7.5,
                intensityRatio: 4.0,
                polarity: Polarity.Negative);

            var decoy = (ClassicDeconvolutionParameters)original.ToDecoyParameters();

            Assert.That(decoy.MinAssumedChargeState, Is.EqualTo(original.MinAssumedChargeState));
            Assert.That(decoy.MaxAssumedChargeState, Is.EqualTo(original.MaxAssumedChargeState));
            Assert.That(decoy.DeconvolutionTolerancePpm, Is.EqualTo(original.DeconvolutionTolerancePpm));
            Assert.That(decoy.IntensityRatioLimit, Is.EqualTo(original.IntensityRatioLimit));
            Assert.That(decoy.Polarity, Is.EqualTo(original.Polarity));
            Assert.That(decoy.DeconvolutionType, Is.EqualTo(original.DeconvolutionType));
        }

        [Test]
        public void Classic_ToDecoyParameters_SetsDecoyIsotopeSpacing()
        {
            var original = new ClassicDeconvolutionParameters(1, 12, 4.0, 3.0);
            var decoy = original.ToDecoyParameters();

            Assert.That(decoy.ExpectedIsotopeSpacing,
                Is.EqualTo(DecoyAveragine.DefaultDecoyIsotopeSpacing).Within(1e-10));
        }

        [Test]
        public void Classic_ToDecoyParameters_UsesDecoyAveragineModel()
        {
            var original = new ClassicDeconvolutionParameters(1, 12, 4.0, 3.0);
            var decoy = original.ToDecoyParameters();

            Assert.That(decoy.AverageResidueModel, Is.InstanceOf<DecoyAveragine>());
        }

        [Test]
        public void Classic_ToDecoyParameters_DoesNotModifyOriginal()
        {
            var original = new ClassicDeconvolutionParameters(1, 12, 4.0, 3.0);
            _ = original.ToDecoyParameters();

            Assert.That(original.ExpectedIsotopeSpacing,
                Is.EqualTo(Constants.C13MinusC12).Within(1e-10),
                "ToDecoyParameters must not modify the original parameters object");
            Assert.That(original.AverageResidueModel, Is.InstanceOf<Averagine>());
        }

        [Test]
        public void Classic_ToDecoyParameters_ReturnsCachedInstance()
        {
            var original = new ClassicDeconvolutionParameters(1, 12, 4.0, 3.0);
            var decoy1 = original.ToDecoyParameters();
            var decoy2 = original.ToDecoyParameters();

            Assert.That(decoy1, Is.SameAs(decoy2),
                "Repeated calls to ToDecoyParameters() should return the same cached instance");
        }

        [Test]
        public void Classic_OriginalSpacing_IsC13MinusC12ByDefault()
        {
            var original = new ClassicDeconvolutionParameters(1, 12, 4.0, 3.0);

            Assert.That(original.ExpectedIsotopeSpacing,
                Is.EqualTo(Constants.C13MinusC12).Within(1e-10));
        }

    }
}
