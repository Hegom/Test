<script setup>
import { ref } from "vue";
import InvoiceService from "./services/InvoiceService";

const amount = ref("");
const isPreferred = ref(false);
const approvers = ref([]);

const determineApprovers = async () => {
  try {
    approvers.value = await InvoiceService.determineApprovers(
      {
        amount: Number(amount.value) || 0,
        isPreferredVendor: isPreferred.value,
      }
    );
  } catch (error) {
    console.error("Error determining approvers", error);
  }
};
</script>
<template>
  <div>
    <h1>Invoice Approval Workflow</h1>
    <div>
      <label>Amount: </label>
      <input type="number" v-model="amount" />
    </div>
    <div>
      <label>
        <input type="checkbox" v-model="isPreferred" />
        Preferred Vendor
      </label>
    </div>
    <div>
      <button @click="determineApprovers">
        Determine Approvers
      </button>
    </div>
    <div>
      <h2>Approvers</h2>
      <p v-if="approvers.length === 0">
        No approvals required
      </p>
      <div v-else>
        <div v-for="(approver, index) in approvers" :key="index">
          <div class="approverBox">
            {{ approver }}
          </div>
          <div v-if="index < approvers.length - 1" class="arrow">
            ↓
          </div>
        </div>
      </div>
    </div>
  </div>
</template>
<style scoped>
.approverBox {
  border: 1px solid #ccc;
  border-radius: 6px;
  padding: 10px;
}

.arrow {
  text-align: center;
  font-size: 24px
}
</style>