using Assets.Scripts.Data;
using System.Threading.Tasks;
using UnityEngine;

namespace HRAOrganGallery
{
    /// <summary>
    /// Not needed as of 5/14/25
    /// </summary>
    public class HighResOrganLoader : MonoBehaviour, IApiResponseHandler<NodeArray>
    {
        // Enter Play Mode Options (domain reload disabled): statics survive between play sessions, so clear them here.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState()
        {
            Instance = null;
        }

        public static HighResOrganLoader Instance;
        [field: SerializeField] public NodeArray T { get; set; }

        [field: SerializeField] public string Url { get; set; }

        [SerializeField] private string _baseUrl = "https://apps.humanatlas.io/hra-api/v1/reference-organ-scene";
        [SerializeField] private string ontologyTermQuery = "?ontology-terms=";
        [SerializeField] private string organQuery = "&organ-iri=";
        [SerializeField] private string sexQuery = "&sex=";

        public string BuildUrl(string organ_iri, string sex = "")
        {
            Url = sex == "" ? _baseUrl + ontologyTermQuery + organ_iri + organQuery + organ_iri : _baseUrl + ontologyTermQuery + organ_iri + organQuery + organ_iri + sexQuery + sex;
            return Url;
        }

        //overload to set new URL depending on organ to load
        public async Task<NodeArray> ShareData(string organ_iri, string sex = "")
        {
            Url = sex == "" ? _baseUrl + ontologyTermQuery + organ_iri + organQuery + organ_iri : _baseUrl + ontologyTermQuery + organ_iri + organQuery + organ_iri + sexQuery + sex;
            await GetNodes();
            return T;
        }

        public void Deserialize(string rawWebResponse)
        {
            var result = rawWebResponse
             .Replace("@id", "jsonLdId")
               .Replace("@type", "jsonLdType")
               .Replace("\"object\":", "\"glbObject\":");

            T = JsonUtility.FromJson<NodeArray>(
                "{ \"nodes\":" +
                result
                + "}"
                );
        }

        public async Task GetNodes()
        {
            WebLoader httpClient = new WebLoader();
            string response = await httpClient.Get(Url);
            Deserialize(response);
        }

        public async Task<NodeArray> ShareData()
        {
            await GetNodes();
            return T;
        }



        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
            }
            else
            {
                Instance = this;
            }
        }

        public Task<NodeArray> ShareData(string url)
        {
            throw new System.NotImplementedException();
        }
    }
}
