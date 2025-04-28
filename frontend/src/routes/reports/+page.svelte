<script lang="ts">
	let { data } = $props();

	let headers = $derived(data.rows[0].values.map((value) => value.month));
</script>

<div class="overflow-x-auto">
	<table class="table">
		<thead>
			<tr>
				<th></th>
				{#each headers as header, index (index)}
					<th class="text-center">{header}</th>
				{/each}
			</tr>
		</thead>
		<tbody>
			{#each data.rows as row, index (index)}
				<tr>
					<th>{row.name}</th>
					{#each row.values as value, index (index)}
						<td class="text-center">{value.minutes}</td>
					{/each}
				</tr>
			{/each}
		</tbody>
		<!-- <tfoot>
        <tr>
          <th></th>
          <th>Name</th>
          <th>Job</th>
          <th>company</th>
          <th>location</th>
          <th>Last Login</th>
          <th>Favorite Color</th>
        </tr>
      </tfoot> -->
	</table>
</div>
