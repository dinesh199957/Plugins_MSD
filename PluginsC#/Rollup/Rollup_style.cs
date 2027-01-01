using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Linq.Expressions;
using System.Security.Principal;
using System.Threading;

namespace Rollup
{
    public class Rollup_style : IPlugin
    {
        public void Execute(IServiceProvider serviceProvider)
        {
            ITracingService tracing = (ITracingService)serviceProvider.GetService(typeof(ITracingService));
            IPluginExecutionContext context = (IPluginExecutionContext)serviceProvider.GetService(typeof(IPluginExecutionContext));
            IOrganizationServiceFactory factory = (IOrganizationServiceFactory)serviceProvider.GetService(typeof(IOrganizationServiceFactory));
            IOrganizationService service = factory.CreateOrganizationService(context.UserId);

            tracing.Trace("Rollup started. Message: {0}", context.MessageName);

            {
                // Obtain the target entity from the input parameters.  
                Entity entity = (Entity)context.InputParameters["Target"];
                Guid lead = Guid.Empty;
                int quantity = 0;
                decimal total = 0m;
                try
                {
                    context.SharedVariables["TotalProdValue"] = total;

                    if (context.MessageName == "Create")
                    {
                        tracing.Trace("Create Message", Array.Empty<object>());
                        if (entity.Contains("custom_lead"))
                        {
                            EntityReference Leadid = entity.GetAttributeValue<EntityReference>("custom_lead");
                            lead = Leadid.Id;
                        }
                    }
                    if (!entity.Contains("custom_quantity") && !entity.Contains("custom_unitprice"))
                    {
                        return;
                    }
                    QueryExpression query = new QueryExpression("custom_leadproduct")
                    {
                        ColumnSet = new ColumnSet("custom_quantity", "custom_unitprice"),
                        Criteria = new FilterExpression
                        {
                            Conditions = { new ConditionExpression("custom_lead", ConditionOperator.Equal, lead) }
                        }
                    };

                    foreach (Entity product in service.RetrieveMultiple(query).Entities)
                    {
                        quantity = product.GetAttributeValue<int>("custom_quantity");
                        Money unitPrice = product.GetAttributeValue<Money>("custom_unitprice");
                        total += quantity * (unitPrice != null ? unitPrice.Value : 0m);
                    }
                    context.SharedVariables["TotalProdValue"] = total;

                    Console.WriteLine("totalamount" + total);

                    Entity RetrieveBudget = new Entity("custom_lead", lead);
                    var Budget = new ColumnSet("custom_budgetamount");
                    var budgetAmount = service.Retrieve("custom_lead", lead, Budget);
                    decimal budgetAmountValue = budgetAmount.GetAttributeValue<Money>("custom_budgetamount")?.Value ?? 0m;
                    if (budgetAmountValue > total)
                    {
                        Entity UpdateLead = new Entity("custom_lead", lead);
                        UpdateLead["custom_totalproductvalue"] = (object)new Money(total);

                        service.Update(UpdateLead);
                    }

                    else
                    {

                        throw new InvalidPluginExecutionException("Your lead's total product value exceeds the budget amount. Please adjust the product values accordingly.");
                    }
                    int depth = context.Depth;
                    tracing.Trace($"depth: {depth}");
                }


                catch (Exception ex)
                {
                    tracing.Trace("Rollup: {0}", new object[1] { ex.ToString() });
                    throw;
                }

            }
        }

            
        
    }
}