using Microsoft.Crm.Sdk.Messages;
using Microsoft.Xrm.Sdk;
using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;

namespace Pre_Validation_plugin
{
    public class lead_score : IPlugin
    {
        public void Execute(IServiceProvider serviceProvider)
        {
            // Obtain the tracing service
            ITracingService tracingService =
            (ITracingService)serviceProvider.GetService(typeof(ITracingService));

            // Obtain the execution context from the service provider.  
            IPluginExecutionContext context = (IPluginExecutionContext)
                serviceProvider.GetService(typeof(IPluginExecutionContext));

            // The InputParameters collection contains all the data passed in the message request.  
            if (context.InputParameters.Contains("Target") &&
                context.InputParameters["Target"] is Entity)
            {
                // Obtain the target entity from the input parameters.  
                Entity entity = (Entity)context.InputParameters["Target"];

                // Obtain the IOrganizationService instance which you will need for  
                // web service calls.  
                IOrganizationServiceFactory serviceFactory =
                    (IOrganizationServiceFactory)serviceProvider.GetService(typeof(IOrganizationServiceFactory));
                IOrganizationService service = serviceFactory.CreateOrganizationService(context.UserId);

                Entity PreImg = context.PreEntityImages["PreImg"];
                

                try
                {

                   /** var request = new RetrieveUserPrivilegeByPrivilegeNameRequest
                    {
                        UserId = context.UserId,
                        PrivilegeName = "prvDeletecustom_lead"
                    };

                    var response = (RetrieveUserPrivilegeByPrivilegeNameResponse)system.Execute(request);
                    bool hasDelete = (bool)response.Results["HasPrivilege"];
                    Console.WriteLine("User has delete privilege:"); **/


                    int FS_budget = 0;
                    int FS_LN = 0;
                    int FS_Email = 0;
                    int FS_phone = 0;
                    int FS_Lnkd_AorC = 0;
                    int FS_product = 0;



                    if (entity.Contains("custom_product"))
                    {
                        FS_product = 20;
                    }

                    if (entity.Contains("custom_mailid"))
                    {
                        FS_Email = 20;
                    }

                    if (entity.Contains("custom_phone"))
                    {
                        FS_phone = 20;
                    }

                    if (entity.Contains("custom_budgetamount"))
                    {
                        FS_budget = 10;
                    }

                    if(entity.Contains("custom_totalproductvalue") && entity.GetAttributeValue<Money>("custom_totalproductvalue") != null)
                        

                    {
                        var totalProductValue = entity.GetAttributeValue<Money>("custom_totalproductvalue").Value;
                        if(totalProductValue > 100000)
                        {
                            FS_budget = 20;
                        }

                    }


                    var linkedAorC = entity.GetAttributeValue<EntityReference>("custom_linkedaccorcontact");
                    string lnkedent = null;
                    if (linkedAorC != null)
                    {
                        lnkedent = linkedAorC.LogicalName;


                        if (lnkedent == "account")
                        {
                            FS_Lnkd_AorC = 20;
                        }

                        else if (lnkedent == "contact")

                        {
                            FS_Lnkd_AorC = 10;
                        }
                    }


                    var LeadScore = FS_budget + FS_LN + FS_Email + FS_phone + FS_Lnkd_AorC + FS_product;
                    Console.WriteLine($"lead score is {LeadScore}");

                    if (LeadScore >= 50)
                    {
                        entity["custom_leadscore"] = LeadScore;
                    }

                    else throw new InvalidPluginExecutionException("Lead score is less than 50, cannot create lead.");

                }

                catch (FaultException<OrganizationServiceFault> ex)
                {
                    throw new InvalidPluginExecutionException("An error occurred in FollowUpPlugin.", ex);
                }

                catch (Exception ex)
                {
                    tracingService.Trace("FollowUpPlugin: {0}", ex.ToString());
                    throw;
                }
            }
        }
    }
}
