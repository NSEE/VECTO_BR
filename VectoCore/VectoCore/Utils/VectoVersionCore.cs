/*
* This file is part of VECTO.
*
* Copyright © 2012-2019 European Union
*
* Developed by Graz University of Technology,
*              Institute of Internal Combustion Engines and Thermodynamics,
*              Institute of Technical Informatics
*
* VECTO is licensed under the EUPL, Version 1.1 or - as soon they will be approved
* by the European Commission - subsequent versions of the EUPL (the "Licence");
* You may not use VECTO except in compliance with the Licence.
* You may obtain a copy of the Licence at:
*
* https://joinup.ec.europa.eu/community/eupl/og_page/eupl
*
* Unless required by applicable law or agreed to in writing, VECTO
* distributed under the Licence is distributed on an "AS IS" basis,
* WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
* See the Licence for the specific language governing permissions and
* limitations under the Licence.
*
* Authors:
*   Stefan Hausberger, hausberger@ivt.tugraz.at, IVT, Graz University of Technology
*   Christian Kreiner, christian.kreiner@tugraz.at, ITI, Graz University of Technology
*   Michael Krisper, michael.krisper@tugraz.at, ITI, Graz University of Technology
*   Raphael Luz, luz@ivt.tugraz.at, IVT, Graz University of Technology
*   Markus Quaritsch, markus.quaritsch@tugraz.at, IVT, Graz University of Technology
*   Martin Rexeis, rexeis@ivt.tugraz.at, IVT, Graz University of Technology
*/

using System.Linq;
using System.Reflection;

namespace TUGraz.VectoCore.Utils
{
	public static class VectoSimulationCore
	{
#if CERTIFICATION_RELEASE
		private const string SUFFIX = "";
#elif RELEASE_CANDIDATE
		private const string SUFFIX = "-RC";
#else
		private const string SUFFIX = "-DEV";
#endif

		public static string VersionNumber => GetVersionNumber();

		/// <summary>
		/// VECTO_BR version written to the SimulationToolVersion element of the XML reports.
		/// The number is defined in Directory.Build.props (VectoBrVersion).
		/// </summary>
		public static string ReportToolVersion => $"VECTO_BR_{GetVectoBrVersion()}{SUFFIX}";

		/// <summary>
		/// VECTO_BR version together with the European VECTO version it is based on.
		/// Shown by vectocmd and written to the header line of the .vsum and .vmod files.
		/// </summary>
		public static string FullVersion => $"{ReportToolVersion} (based on VECTO {GetBaseVersion()})";

		public static string BranchSuffix => SUFFIX;

		private static string GetVectoBrVersion()
		{
			return typeof(VectoSimulationCore).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
				.FirstOrDefault(a => a.Key == "VectoBrVersion")?.Value ?? "?";
		}

		private static string GetVersionNumber()
		{
			return $"{GetBaseVersion()}{SUFFIX}";
		}

		private static string GetBaseVersion()
		{
			var version = typeof(VectoSimulationCore).Assembly.GetName().Version;

			return $"{version.Major}.{version.Minor}.{version.Build}";
		}
	}
}