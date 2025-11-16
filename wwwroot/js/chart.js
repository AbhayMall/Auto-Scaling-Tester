// wwwroot/js/chart.js

document.addEventListener('DOMContentLoaded', function () {
    // Get the chart canvas element
    const ctx = document.getElementById('chart').getContext('2d');

    // Extract data from the page (passed from the view)
    const timestamps = JSON.parse(document.getElementById('timestamps').textContent);
    const cpuData = JSON.parse(document.getElementById('cpuData').textContent);
    const instancesData = JSON.parse(document.getElementById('instancesData').textContent);
    const actions = JSON.parse(document.getElementById('actions').textContent);

    // Create annotations for scaling events
    const scalingEvents = [];
    actions.forEach((action, index) => {
        if (action.includes('✅')) {
            scalingEvents.push({
                type: 'line',
                mode: 'vertical',
                scaleID: 'x',
                value: index,
                borderColor: action.includes('Out') ? 'rgba(76, 175, 80, 0.7)' : 'rgba(244, 67, 54, 0.7)',
                borderWidth: 2,
                borderDash: [6, 6],
                label: {
                    content: action,
                    enabled: true,
                    position: 'top'
                }
            });
        }
    });

    // Create the chart
    const chart = new Chart(ctx, {
        type: 'line',
        data: {
            labels: timestamps,
            datasets: [
                {
                    label: 'CPU Usage (%)',
                    data: cpuData,
                    borderColor: 'rgba(54, 162, 235, 1)',
                    backgroundColor: 'rgba(54, 162, 235, 0.1)',
                    borderWidth: 2,
                    tension: 0.3,
                    yAxisID: 'y'
                },
                {
                    label: 'Instances Running',
                    data: instancesData,
                    borderColor: 'rgba(255, 159, 64, 1)',
                    backgroundColor: 'rgba(255, 159, 64, 0.1)',
                    borderWidth: 3,
                    tension: 0.1,
                    pointRadius: 5,
                    pointHoverRadius: 7,
                    yAxisID: 'y1'
                }
            ]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            interaction: {
                mode: 'index',
                intersect: false
            },
            plugins: {
                tooltip: {
                    callbacks: {
                        label: function (context) {
                            let label = context.dataset.label || '';
                            if (label) {
                                label += ': ';
                            }
                            label += context.parsed.y;
                            if (context.datasetIndex === 0) {
                                label += '%';
                            }
                            return label;
                        },
                        afterLabel: function (context) {
                            const dataIndex = context.dataIndex;
                            return actions[dataIndex] || '';
                        }
                    }
                },
                annotation: {
                    annotations: scalingEvents
                },
                legend: {
                    position: 'top',
                }
            },
            scales: {
                x: {
                    title: {
                        display: true,
                        text: 'Time'
                    }
                },
                y: {
                    type: 'linear',
                    display: true,
                    position: 'left',
                    title: {
                        display: true,
                        text: 'CPU Usage (%)'
                    },
                    min: 0,
                    max: 100,
                    grid: {
                        drawOnChartArea: false
                    }
                },
                y1: {
                    type: 'linear',
                    display: true,
                    position: 'right',
                    title: {
                        display: true,
                        text: 'Instances'
                    },
                    min: function (context) {
                        const min = Math.min(...instancesData);
                        return Math.max(0, min - 1);
                    },
                    max: function (context) {
                        const max = Math.max(...instancesData);
                        return max + 1;
                    },
                    grid: {
                        drawOnChartArea: false
                    },
                    ticks: {
                        stepSize: 1,
                        precision: 0
                    }
                }
            }
        }
    });
});